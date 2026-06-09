using Microsoft.Data.SqlClient;
using System.Windows;

namespace AdminTool
{
    public partial class LoginWindow : Window
    {
        public bool LoginSuccessful { get; private set; } = false;

        public LoginWindow()
        {
            InitializeComponent();
            Loaded += (_, _) => TxtLogin.Focus();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = TxtLogin.Text.Trim();
            string password = PwdPassword.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                ShowError("Введите логин и пароль.");
                return;
            }

            try
            {
                using var conn = new SqlConnection(App.ConnectionString);
                conn.Open();

                bool hasRole = ColumnExists(conn, "Users", "Role");
                string sql = hasRole
                    ? "SELECT PasswordHash, Role FROM Users WHERE Login = @login"
                    : "SELECT PasswordHash, 'admin' FROM Users WHERE Login = @login";

                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@login", login);
                using var reader = cmd.ExecuteReader();

                if (!reader.Read())
                {
                    ShowError("Неверный логин или пароль.");
                    return;
                }

                string hash = reader.GetString(0);
                string role = reader.GetString(1);

                if (!BCrypt.Net.BCrypt.Verify(password, hash))
                {
                    ShowError("Неверный логин или пароль.");
                    return;
                }

                if (hasRole && role != "admin")
                {
                    ShowError("Доступ запрещён. Требуется роль администратора.");
                    return;
                }

                App.CurrentAdminLogin = login;
                LoginSuccessful = true;
                Close();
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка подключения:\n{ex.Message}");
            }
        }

        private static bool ColumnExists(SqlConnection conn, string table, string column)
        {
            using var cmd = new SqlCommand(
                "SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME=@t AND COLUMN_NAME=@c", conn);
            cmd.Parameters.AddWithValue("@t", table);
            cmd.Parameters.AddWithValue("@c", column);
            return (int)cmd.ExecuteScalar()! > 0;
        }

        private void ShowError(string msg)
        {
            TxtError.Text = msg;
            TxtError.Visibility = Visibility.Visible;
        }
    }
}
