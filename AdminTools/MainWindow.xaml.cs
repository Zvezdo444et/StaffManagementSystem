using Microsoft.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace AdminTool
{
    public class UserRow
    {
        public int Id { get; set; }
        public string Login { get; set; } = "";
        public string Role { get; set; } = "";
    }

    public partial class MainWindow : Window
    {
        private bool _roleColumnExists = false;
        private int? _selectedUserId = null;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                using var conn = new SqlConnection(App.ConnectionString);
                conn.Open();

                _roleColumnExists = ColumnExists(conn, "Users", "Role");

                var builder = new SqlConnectionStringBuilder(App.ConnectionString);
                TxtDbName.Text = builder.InitialCatalog;

                TxtRoleNote.Text = _roleColumnExists
                    ? "Роли активны — колонка Role найдена."
                    : "Колонки Role нет — роли недоступны.";

                LoadUsers(conn);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке:\n{ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void NavUsers_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            UsersPanel.Visibility = Visibility.Visible;
            SettingsPanel.Visibility = Visibility.Collapsed;
            TxtTopbarTitle.Text = "Управление пользователями";
            BtnRefreshBar.Visibility = Visibility.Visible;
        }

        private void NavSettings_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            UsersPanel.Visibility = Visibility.Collapsed;
            SettingsPanel.Visibility = Visibility.Visible;
            TxtTopbarTitle.Text = "Настройки";
            BtnRefreshBar.Visibility = Visibility.Collapsed;
            TxtSettingsSelectedUser.Text = App.CurrentAdminLogin;
        }

        private static bool ColumnExists(SqlConnection conn, string table, string column)
        {
            using var cmd = new SqlCommand(
                "SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME=@t AND COLUMN_NAME=@c", conn);
            cmd.Parameters.AddWithValue("@t", table);
            cmd.Parameters.AddWithValue("@c", column);
            return (int)cmd.ExecuteScalar()! > 0;
        }

        private void LoadUsers(SqlConnection conn)
        {
            string sql = _roleColumnExists
                ? "SELECT Id, Login, Role FROM Users ORDER BY Id"
                : "SELECT Id, Login, '' AS Role FROM Users ORDER BY Id";

            using var cmd = new SqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            var list = new List<UserRow>();
            while (reader.Read())
                list.Add(new UserRow
                {
                    Id = reader.GetInt32(0),
                    Login = reader.GetString(1),
                    Role = reader.IsDBNull(2) ? "" : reader.GetString(2)
                });

            UsersGrid.ItemsSource = list;
            TxtUserCount.Text = $"{list.Count} {Plural(list.Count, "пользователь", "пользователя", "пользователей")}";
            TxtSubtitle.Text = $"Всего в базе: {list.Count}";
        }

        private void RefreshUsers()
        {
            try
            {
                using var conn = new SqlConnection(App.ConnectionString);
                conn.Open();
                LoadUsers(conn);
                TxtFooter.Text = "Список обновлён";
            }
            catch (Exception ex)
            {
                ShowMessage($"Ошибка обновления: {ex.Message}", isError: true);
            }
        }

        private static string Plural(int n, string one, string few, string many)
        {
            int mod10 = n % 10, mod100 = n % 100;
            if (mod10 == 1 && mod100 != 11) return one;
            if (mod10 >= 2 && mod10 <= 4 && (mod100 < 10 || mod100 >= 20)) return few;
            return many;
        }
        private void BtnRefresh_Click(object sender, RoutedEventArgs e) => RefreshUsers();

        private void BtnNew_Click(object sender, RoutedEventArgs e)
        {
            UsersGrid.SelectedItem = null;
            ClearForm(isNew: true);
            TxtLogin.Focus();
        }

        private void UsersGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (UsersGrid.SelectedItem is not UserRow row)
                return;

            _selectedUserId = row.Id;
            TxtLogin.Text = row.Login;
            PwdPassword.Password = "";
            PwdConfirm.Password = "";

            foreach (ComboBoxItem item in CmbRole.Items)
                if (item.Content?.ToString() == row.Role)
                { item.IsSelected = true; break; }

            TxtPanelMode.Text = "РЕДАКТИРОВАНИЕ";
            TxtPanelName.Text = row.Login;
            TxtPwdHint.Visibility = Visibility.Visible;
            TxtPwdHintNew.Visibility = Visibility.Collapsed;
            BtnDelete.IsEnabled = true;
            HideMessage();
            TxtFooter.Text = $"Выбран: {row.Login}  ·  ID {row.Id}";
        }

        private void ClearForm(bool isNew)
        {
            _selectedUserId = null;
            TxtLogin.Text = "";
            PwdPassword.Password = "";
            PwdConfirm.Password = "";
            PwdQuickNew.Password = "";
            TxtPwdHint.Visibility = Visibility.Collapsed;
            TxtPwdHintNew.Visibility = Visibility.Collapsed;
            (CmbRole.Items[0] as ComboBoxItem)!.IsSelected = true;
            TxtPanelMode.Text = "НОВЫЙ ПОЛЬЗОВАТЕЛЬ";
            TxtPanelName.Text = "Заполните поля";
            BtnDelete.IsEnabled = false;
            HideMessage();
            TxtFooter.Text = "Заполните форму и нажмите «Сохранить»";
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            string login = TxtLogin.Text.Trim();
            string password = PwdPassword.Password;
            string confirm = PwdConfirm.Password;
            string role = (CmbRole.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "user";

            if (string.IsNullOrEmpty(login))
            { ShowMessage("Введите логин.", isError: true); return; }

            if (_selectedUserId == null && string.IsNullOrEmpty(password))
            { ShowMessage("Для нового пользователя введите пароль.", isError: true); return; }

            if (!string.IsNullOrEmpty(password))
            {
                if (password != confirm)
                { ShowMessage("Пароли не совпадают.", isError: true); return; }
                if (password.Length < 4)
                { ShowMessage("Пароль — минимум 4 символа.", isError: true); return; }
            }

            try
            {
                using var conn = new SqlConnection(App.ConnectionString);
                conn.Open();

                if (_selectedUserId == null)
                    CreateUser(conn, login, password, role);
                else
                    UpdateUser(conn, _selectedUserId.Value, login, password, role);

                LoadUsers(conn);
                ShowMessage(_selectedUserId == null
                    ? $"Пользователь «{login}» создан."
                    : $"Пользователь «{login}» обновлён.", isError: false);
                TxtPanelName.Text = login;
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627)
            {
                ShowMessage($"Логин «{login}» уже занят.", isError: true);
            }
            catch (Exception ex)
            {
                ShowMessage($"Ошибка: {ex.Message}", isError: true);
            }
        }

        private void CreateUser(SqlConnection conn, string login, string password, string role)
        {
            string hash = BCrypt.Net.BCrypt.HashPassword(password);
            string sql = _roleColumnExists
                ? "INSERT INTO Users (Login, PasswordHash, Role) VALUES (@l, @h, @r)"
                : "INSERT INTO Users (Login, PasswordHash) VALUES (@l, @h)";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@l", login);
            cmd.Parameters.AddWithValue("@h", hash);
            if (_roleColumnExists) cmd.Parameters.AddWithValue("@r", role);
            cmd.ExecuteNonQuery();
        }

        private void UpdateUser(SqlConnection conn, int id, string login, string password, string role)
        {
            bool changePwd = !string.IsNullOrEmpty(password);
            string sql = _roleColumnExists
                ? (changePwd ? "UPDATE Users SET Login=@l, PasswordHash=@h, Role=@r WHERE Id=@id"
                             : "UPDATE Users SET Login=@l, Role=@r WHERE Id=@id")
                : (changePwd ? "UPDATE Users SET Login=@l, PasswordHash=@h WHERE Id=@id"
                             : "UPDATE Users SET Login=@l WHERE Id=@id");
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@l", login);
            cmd.Parameters.AddWithValue("@id", id);
            if (changePwd) cmd.Parameters.AddWithValue("@h", BCrypt.Net.BCrypt.HashPassword(password));
            if (_roleColumnExists) cmd.Parameters.AddWithValue("@r", role);
            cmd.ExecuteNonQuery();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedUserId == null) return;
            string login = TxtLogin.Text.Trim();
            string role = (CmbRole.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "";

            try
            {
                using var conn = new SqlConnection(App.ConnectionString);
                conn.Open();

                if (_roleColumnExists && role == "admin")
                {
                    using var countCmd = new SqlCommand(
                        "SELECT COUNT(*) FROM Users WHERE Role = 'admin'", conn);
                    int adminCount = (int)countCmd.ExecuteScalar()!;
                    if (adminCount <= 1)
                    {
                        ShowMessage("Нельзя удалить единственного администратора.", isError: true);
                        return;
                    }
                }

                var dlg = new DeleteConfirmDialog(login) { Owner = this };
                if (dlg.ShowDialog() != true) return;

                using var cmd = new SqlCommand("DELETE FROM Users WHERE Id=@id", conn);
                cmd.Parameters.AddWithValue("@id", _selectedUserId.Value);
                cmd.ExecuteNonQuery();
                LoadUsers(conn);
                ClearForm(isNew: true);
                ShowMessage($"Пользователь «{login}» удалён.", isError: false);
            }
            catch (Exception ex) { ShowMessage($"Ошибка: {ex.Message}", isError: true); }
        }

        private void BtnQuickPassword_Click(object sender, RoutedEventArgs e)
        {
            string pwd = PwdQuickNew.Password;
            if (string.IsNullOrEmpty(pwd))
            { ShowMessageSettings("Введите новый пароль.", isError: true); return; }
            if (pwd.Length < 4)
            { ShowMessageSettings("Пароль — минимум 4 символа.", isError: true); return; }

            try
            {
                string hash = BCrypt.Net.BCrypt.HashPassword(pwd);
                using var conn = new SqlConnection(App.ConnectionString);
                conn.Open();
                using var cmd = new SqlCommand("UPDATE Users SET PasswordHash=@h WHERE Login=@login", conn);
                cmd.Parameters.AddWithValue("@h", hash);
                cmd.Parameters.AddWithValue("@login", App.CurrentAdminLogin);
                cmd.ExecuteNonQuery();
                PwdQuickNew.Password = "";
                ShowMessageSettings($"Пароль администратора «{App.CurrentAdminLogin}» успешно изменён.", isError: false);
            }
            catch (Exception ex) { ShowMessageSettings($"Ошибка: {ex.Message}", isError: true); }
        }
        private void ShowMessage(string text, bool isError)
        {
            TxtMessage.Text = text;
            MsgBorder.Background = isError
                ? new SolidColorBrush(Color.FromRgb(30, 10, 10))
                : new SolidColorBrush(Color.FromRgb(10, 25, 15));
            MsgBorder.BorderBrush = isError
                ? new SolidColorBrush(Color.FromRgb(183, 28, 28))
                : new SolidColorBrush(Color.FromRgb(27, 94, 32));
            MsgBorder.BorderThickness = new Thickness(1);
            TxtMessage.Foreground = isError
                ? new SolidColorBrush(Color.FromRgb(239, 154, 154))
                : new SolidColorBrush(Color.FromRgb(129, 199, 132));
            MsgBorder.Visibility = Visibility.Visible;
        }

        private void ShowMessageSettings(string text, bool isError)
        {
            TxtMessageSettings.Text = text;
            MsgBorderSettings.Background = isError
                ? new SolidColorBrush(Color.FromRgb(30, 10, 10))
                : new SolidColorBrush(Color.FromRgb(10, 25, 15));
            MsgBorderSettings.BorderBrush = isError
                ? new SolidColorBrush(Color.FromRgb(183, 28, 28))
                : new SolidColorBrush(Color.FromRgb(27, 94, 32));
            MsgBorderSettings.BorderThickness = new Thickness(1);
            TxtMessageSettings.Foreground = isError
                ? new SolidColorBrush(Color.FromRgb(239, 154, 154))
                : new SolidColorBrush(Color.FromRgb(129, 199, 132));
            MsgBorderSettings.Visibility = Visibility.Visible;
        }

        private void HideMessage() => MsgBorder.Visibility = Visibility.Collapsed;
    }
    public class DeleteConfirmDialog : Window
    {
        private readonly string _expectedLogin;
        private readonly TextBox _input;
        private readonly Button _btnConfirm;
        private readonly TextBlock _txtError;

        public DeleteConfirmDialog(string login)
        {
            _expectedLogin = login;

            Title = "Подтверждение удаления";
            Width = 420; Height = 260;
            MinWidth = 420; MinHeight = 260;
            ResizeMode = ResizeMode.NoResize;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            Background = new SolidColorBrush(Color.FromRgb(15, 25, 35));

            var root = new StackPanel { Margin = new Thickness(28) };

            root.Children.Add(new TextBlock
            {
                Text = "ПОДТВЕРЖДЕНИЕ УДАЛЕНИЯ",
                FontSize = 10, FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Color.FromRgb(198, 40, 40)),
                Margin = new Thickness(0, 0, 0, 6)
            });

            root.Children.Add(new TextBlock
            {
                Text = $"Введите логин «{login}» для подтверждения:",
                FontSize = 13, Foreground = new SolidColorBrush(Color.FromRgb(207, 216, 220)),
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 0, 0, 14)
            });

            _input = new TextBox
            {
                Height = 38, FontSize = 13,
                Foreground = Brushes.White, CaretBrush = Brushes.White,
                Background = new SolidColorBrush(Color.FromRgb(28, 43, 56)),
                BorderBrush = new SolidColorBrush(Color.FromRgb(42, 63, 82)),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(10, 0, 10, 0),
                VerticalContentAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 6)
            };
            _input.TextChanged += (_, _) => UpdateConfirmButton();
            root.Children.Add(_input);

            _txtError = new TextBlock
            {
                Text = "Логин не совпадает",
                FontSize = 11,
                Foreground = new SolidColorBrush(Color.FromRgb(239, 154, 154)),
                Margin = new Thickness(0, 0, 0, 14),
                Visibility = Visibility.Collapsed
            };
            root.Children.Add(_txtError);

            var btnPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right
            };

            var btnCancel = new Button
            {
                Content = "Отмена", Width = 100, Height = 36,
                Foreground = new SolidColorBrush(Color.FromRgb(120, 144, 156)),
                Background = Brushes.Transparent,
                BorderBrush = new SolidColorBrush(Color.FromRgb(42, 63, 82)),
                BorderThickness = new Thickness(1),
                Cursor = Cursors.Hand,
                Margin = new Thickness(0, 0, 10, 0)
            };
            btnCancel.Click += (_, _) => { DialogResult = false; };

            _btnConfirm = new Button
            {
                Content = "Удалить", Width = 100, Height = 36,
                Foreground = Brushes.White,
                Background = new SolidColorBrush(Color.FromRgb(198, 40, 40)),
                BorderThickness = new Thickness(0),
                Cursor = Cursors.Hand,
                IsEnabled = false
            };
            _btnConfirm.Click += (_, _) => { DialogResult = true; };

            btnPanel.Children.Add(btnCancel);
            btnPanel.Children.Add(_btnConfirm);
            root.Children.Add(btnPanel);

            Content = root;
            Loaded += (_, _) => _input.Focus();
        }

        private void UpdateConfirmButton()
        {
            bool match = _input.Text.Trim() == _expectedLogin;
            _btnConfirm.IsEnabled = match;
            _txtError.Visibility = _input.Text.Length > 0 && !match
                ? Visibility.Visible : Visibility.Collapsed;
        }
    }
}
