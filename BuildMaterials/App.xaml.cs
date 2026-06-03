using System.Windows;
using BuildMaterials.Helpers;
using BuildMaterials.Services;
using BuildMaterials.Views;

namespace BuildMaterials;

public partial class App : Application
{
    private async void App_OnStartup(object sender, StartupEventArgs e)
    {
        ConfigManager.LoadConfiguration();

        try
        {
            await DatabaseHelper.InitializeDatabaseAsync();

            if (!await DatabaseHelper.IsDatabasePopulatedAsync())
            {
                var result = MessageBox.Show(
                    "База данных пуста. Выполнить импорт данных из папки «импорт»?",
                    "Импорт данных",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                    await DataImporter.RunImportAsync();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Не удалось подключиться к PostgreSQL.\n\n{ex.Message}\n\n" +
                "Проверьте appsettings.json и выполните скрипт database/init.sql.",
                "Ошибка БД",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }

        var login = new AuthWindow();
        login.Show();
    }
}