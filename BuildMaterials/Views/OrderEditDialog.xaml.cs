using System.Collections.ObjectModel;
using System.Windows;
using BuildMaterials.Models;
using BuildMaterials.Services;

namespace BuildMaterials.Views;

public partial class OrderEditDialog : Window
{
    private readonly OrderEntity _order;
    private readonly ObservableCollection<OrderLine> _orderLines = [];
    private List<ProductItem> _availableProducts = [];

    public OrderEditDialog(OrderEntity order)
    {
        InitializeComponent();
        _order = order;
        Title = order.Id == 0 ? "Заказ — добавление" : "Заказ — редактирование";
        Loaded += async (_, _) => await OnLoadedAsync();
    }

    private async Task OnLoadedAsync()
    {
        var locations = await OrderRepository.GetAllPickupLocationsAsync();
        PickupCombo.ItemsSource = locations;
        if (_order.PickupLocationId.HasValue)
            PickupCombo.SelectedItem = locations.FirstOrDefault(l => l.Id == _order.PickupLocationId);

        _availableProducts = await ProductRepository.GetAllProductsAsync();
        ProductCombo.ItemsSource = _availableProducts;

        NumberInput.Text = _order.Number == 0 ? "" : _order.Number.ToString();
        OrderDatePicker.SelectedDate = _order.CreatedDate;
        DeliveryDatePicker.SelectedDate = _order.PickupDeadline;
        CustomerInput.Text = _order.CustomerName;
        CodeInput.Text = _order.AccessCode;
        StatusInput.Text = string.IsNullOrWhiteSpace(_order.OrderStatus) ? "Новый" : _order.OrderStatus;

        foreach (var line in _order.OrderLines)
        {
            _orderLines.Add(new OrderLine
            {
                Id = line.Id,
                ParentOrderId = line.ParentOrderId,
                ProductRefId = line.ProductRefId,
                ProductCode = line.ProductCode,
                ProductTitle = line.ProductTitle,
                Quantity = line.Quantity
            });
        }

        ItemsGrid.ItemsSource = _orderLines;
    }

    private void OnAddItemClick(object sender, RoutedEventArgs e)
    {
        if (ProductCombo.SelectedItem is not ProductItem product)
            return;

        if (!int.TryParse(QuantityInput.Text, out var qty) || qty <= 0)
        {
            MessageBox.Show("Укажите количество.", "Внимание");
            return;
        }

        var existing = _orderLines.FirstOrDefault(l => l.ProductRefId == product.Id);
        if (existing != null)
            existing.Quantity += qty;
        else
        {
            _orderLines.Add(new OrderLine
            {
                ProductRefId = product.Id,
                ProductCode = product.Code,
                ProductTitle = product.Title,
                Quantity = qty
            });
        }
    }

    private void OnRemoveItemClick(object sender, RoutedEventArgs e)
    {
        if (ItemsGrid.SelectedItem is OrderLine line)
            _orderLines.Remove(line);
    }

    private async void OnSaveClick(object sender, RoutedEventArgs e)
    {
        if (!int.TryParse(NumberInput.Text, out var number) || number <= 0)
        {
            MessageBox.Show("Укажите номер заказа.", "Ошибка");
            return;
        }

        if (OrderDatePicker.SelectedDate == null || DeliveryDatePicker.SelectedDate == null)
        {
            MessageBox.Show("Укажите даты.", "Ошибка");
            return;
        }

        if (_orderLines.Count == 0)
        {
            MessageBox.Show("Добавьте позиции в заказ.", "Ошибка");
            return;
        }

        _order.Number = number;
        _order.CreatedDate = OrderDatePicker.SelectedDate.Value;
        _order.PickupDeadline = DeliveryDatePicker.SelectedDate.Value;
        _order.PickupLocationId = (PickupCombo.SelectedItem as PickupLocation)?.Id;
        _order.CustomerName = CustomerInput.Text.Trim();
        _order.AccessCode = CodeInput.Text.Trim();
        _order.OrderStatus = StatusInput.Text.Trim();
        _order.OrderLines = _orderLines.ToList();

        try
        {
            await OrderRepository.SaveOrderAsync(_order);
            DialogResult = true;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка");
        }
    }
}