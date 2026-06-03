using System.Windows;
using Microsoft.Win32;
using BuildMaterials.Helpers;
using BuildMaterials.Models;
using BuildMaterials.Services;

namespace BuildMaterials.Views;

public partial class MainWindow : Window
{
    private readonly bool _guestModeOnly;
    private ProductsCatalog? _productsCatalog;
    private OrdersManagement? _ordersManagement;

    public MainWindow(bool showOnlyProducts)
    {
        InitializeComponent();
        _guestModeOnly = showOnlyProducts;

        if (_guestModeOnly)
        {
            Title = "ООО «СтройМатериалы» — Товары (гость)";
            UserInfoText.Text = "Роль: Гость";
            OrdersNavBtn.Visibility = Visibility.Collapsed;
        }
        else
        {
            var user = SessionManager.ActiveUser!;
            UserInfoText.Text = $"{user.FullName} | Роль: {user.RoleTitle}";
            OrdersNavBtn.Visibility = SessionManager.CanViewAllOrders
                ? Visibility.Visible
                : Visibility.Collapsed;
            Title = $"ООО «СтройМатериалы» — {user.RoleTitle}";

            if (SessionManager.CurrentRole == UserRole.Admin)
            {
                ExportExcelBtn.Visibility = Visibility.Visible;
                ImportExcelBtn.Visibility = Visibility.Visible;
            }
        }

        ShowProductsView();
    }

    private async void OnExportExcelClick(object sender, RoutedEventArgs e)
    {
        var dialog = new SaveFileDialog
        {
            Title = "Экспорт всех таблиц в Excel",
            Filter = "Excel (*.xlsx)|*.xlsx",
            FileName = $"BuildMaterials_{DateTime.Now:yyyyMMdd_HHmm}.xlsx",
            DefaultExt = ".xlsx"
        };

        if (dialog.ShowDialog() != true) return;

        try
        {
            ExportExcelBtn.IsEnabled = false;
            ImportExcelBtn.IsEnabled = false;
            await ExcelDataExchange.ExportFullDatabaseAsync(dialog.FileName);
            MessageBox.Show($"Данные экспортированы в файл:\n{dialog.FileName}", "Экспорт",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            ExportExcelBtn.IsEnabled = true;
            ImportExcelBtn.IsEnabled = true;
        }
    }

    private async void OnImportExcelClick(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = "Импорт всех таблиц из Excel",
            Filter = "Excel (*.xlsx)|*.xlsx"
        };

        if (dialog.ShowDialog() != true) return;

        if (MessageBox.Show(
                "Импорт заменит все данные в таблицах (кроме ролей — они дополняются).\nПродолжить?",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning) != MessageBoxResult.Yes)
            return;

        try
        {
            ExportExcelBtn.IsEnabled = false;
            ImportExcelBtn.IsEnabled = false;
            await ExcelDataExchange.ImportFullDatabaseAsync(dialog.FileName);
            MessageBox.Show("Импорт успешно завершён.", "Импорт",
                MessageBoxButton.OK, MessageBoxImage.Information);
            RefreshCurrentView();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка импорта: {ex.Message}", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            ExportExcelBtn.IsEnabled = true;
            ImportExcelBtn.IsEnabled = true;
        }
    }

    private void RefreshCurrentView()
    {
        if (MainContent.Content is ProductsCatalog pc)
            pc.RefreshData();
        else if (MainContent.Content is OrdersManagement om)
            om.RefreshData();
    }

    private void ShowProductsView()
    {
        _productsCatalog ??= new ProductsCatalog();
        MainContent.Content = _productsCatalog;
        _productsCatalog.RefreshData();
    }

    private void ShowOrdersView()
    {
        if (!SessionManager.CanViewAllOrders) return;
        _ordersManagement ??= new OrdersManagement();
        MainContent.Content = _ordersManagement;
        _ordersManagement.RefreshData();
    }

    private void OnProductsNavClick(object sender, RoutedEventArgs e) => ShowProductsView();
    private void OnOrdersNavClick(object sender, RoutedEventArgs e) => ShowOrdersView();

    private void OnLogoutClick(object sender, RoutedEventArgs e)
    {
        SessionManager.ActiveUser = null;
        var login = new AuthWindow();
        login.Show();
        Close();
    }
}