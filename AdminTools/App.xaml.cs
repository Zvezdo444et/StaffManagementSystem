using System.IO;
using System.Text.Json;
using System.Windows;

namespace AdminTool
{
    public partial class App : Application
    {
        public static string ConnectionString { get; private set; } = "";
        public static string CurrentAdminLogin { get; set; } = "";

        private void App_Startup(object sender, StartupEventArgs e)
        {
            try
            {
                string exeDir = Path.GetDirectoryName(Environment.ProcessPath!)
                                ?? AppContext.BaseDirectory;
                string jsonPath = Path.Combine(exeDir, "connection.json");

                if (!File.Exists(jsonPath))
                    throw new FileNotFoundException(
                        $"Файл connection.json не найден рядом с AdminTool.exe.\n\nОжидается путь:\n{jsonPath}");

                string json = File.ReadAllText(jsonPath);
                using var doc = JsonDocument.Parse(json);
                ConnectionString = doc.RootElement
                    .GetProperty("ConnectionStrings")
                    .GetProperty("DefaultConnection")
                    .GetString()
                    ?? throw new InvalidOperationException(
                        "Ключ ConnectionStrings:DefaultConnection не найден в connection.json.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка конфигурации",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown();
                return;
            }

            var loginWindow = new LoginWindow();
            loginWindow.ShowDialog();

            if (loginWindow.LoginSuccessful)
            {
                var main = new MainWindow();
                main.Closed += (_, _) => Shutdown();
                main.Show();
            }
            else
            {
                Shutdown();
            }
        }
    }
}
