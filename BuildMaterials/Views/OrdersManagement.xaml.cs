using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using BuildMaterials.Helpers;
using BuildMaterials.Models;
using BuildMaterials.Services;

namespace BuildMaterials.Views;

public partial class OrdersManagement : UserControl
{
    public OrdersManagement()
    {
        InitializeComponent();
        AdminActions.Visibility = SessionManager.CanModifyOrders ? Visibility.Visible : Visibility.Collapsed;
    }

    public async void RefreshData() => await LoadOrdersDataAsync();

    private async Task LoadOrdersDataAsync()
    {
        try
        {
            var orders = await OrderRepository.GetAllOrdersAsync();
            OrdersGrid.ItemsSource = new ObservableCollection<OrderEntity>(orders);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка загрузки заказов: {ex.Message}", "Ошибка");
        }
    }

    private OrderEntity? SelectedOrder => OrdersGrid.SelectedItem as OrderEntity;

    private async void OnAddClick(object sender, RoutedEventArgs e)
    {
        var dialog = new OrderEditDialog(new OrderEntity { CreatedDate = DateTime.Today, PickupDeadline = DateTime.Today.AddDays(3) });
        if (dialog.ShowDialog() == true)
            await LoadOrdersDataAsync();
    }

    private async void OnEditClick(object sender, RoutedEventArgs e)
    {
        if (SelectedOrder == null)
        {
            MessageBox.Show("Выберите заказ.", "Внимание");
            return;
        }

        var dialog = new OrderEditDialog(SelectedOrder);
        if (dialog.ShowDialog() == true)
            await LoadOrdersDataAsync();
    }

    private async void OnDeleteClick(object sender, RoutedEventArgs e)
    {
        if (SelectedOrder == null)
        {
            MessageBox.Show("Выберите заказ.", "Внимание");
            return;
        }

        if (MessageBox.Show($"Удалить заказ №{SelectedOrder.Number}?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            return;

        try
        {
            await OrderRepository.DeleteOrderAsync(SelectedOrder.Id);
            await LoadOrdersDataAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Не удалось удалить: {ex.Message}", "Ошибка");
        }
    }

    private void OnOrderSelectionChanged(object sender, SelectionChangedEventArgs e) { }
}