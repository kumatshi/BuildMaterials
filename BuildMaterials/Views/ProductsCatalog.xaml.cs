using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using BuildMaterials.Helpers;
using BuildMaterials.Models;
using BuildMaterials.Services;

namespace BuildMaterials.Views;

public partial class ProductsCatalog : UserControl
{
    private List<ProductItem> _allProducts = [];

    public ProductsCatalog()
    {
        InitializeComponent();

        FilterSection.Visibility = SessionManager.CanUseFilters ? Visibility.Visible : Visibility.Collapsed;
        AdminActions.Visibility = SessionManager.CanModifyProducts ? Visibility.Visible : Visibility.Collapsed;

        if (SessionManager.CanUseFilters)
        {
            SortDropdown.ItemsSource = new[]
            {
                "Наименование (А-Я)",
                "Наименование (Я-А)",
                "Цена (возр.)",
                "Цена (убыв.)",
                "Скидка (возр.)",
                "Скидка (убыв.)"
            };
            SortDropdown.SelectedIndex = 0;
        }
    }

    public async void RefreshData() => await LoadProductsDataAsync();

    private async Task LoadProductsDataAsync()
    {
        try
        {
            _allProducts = await ProductRepository.GetAllProductsAsync();
            if (SessionManager.CanUseFilters)
                PopulateFilterOptions();
            ApplyCurrentFilters();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка загрузки товаров: {ex.Message}", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void PopulateFilterOptions()
    {
        var categories = _allProducts.Select(p => p.Group).Distinct().OrderBy(x => x).ToList();
        categories.Insert(0, "Все");
        CategoryDropdown.ItemsSource = categories;
        CategoryDropdown.SelectedIndex = 0;

        var suppliers = _allProducts.Select(p => p.Vendor).Distinct().OrderBy(x => x).ToList();
        suppliers.Insert(0, "Все");
        SupplierDropdown.ItemsSource = suppliers;
        SupplierDropdown.SelectedIndex = 0;
    }

    private void ApplyCurrentFilters()
    {
        IEnumerable<ProductItem> query = _allProducts;

        if (SessionManager.CanUseFilters)
        {
            var searchText = SearchInput.Text.Trim();
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                query = query.Where(p =>
                    p.Title.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                    p.Code.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                    p.Details.Contains(searchText, StringComparison.OrdinalIgnoreCase));
            }

            if (CategoryDropdown.SelectedItem is string category && category != "Все")
                query = query.Where(p => p.Group == category);

            if (SupplierDropdown.SelectedItem is string supplier && supplier != "Все")
                query = query.Where(p => p.Vendor == supplier);

            query = SortDropdown.SelectedIndex switch
            {
                1 => query.OrderByDescending(p => p.Title),
                2 => query.OrderBy(p => p.Cost),
                3 => query.OrderByDescending(p => p.Cost),
                4 => query.OrderBy(p => p.SalePercent),
                5 => query.OrderByDescending(p => p.SalePercent),
                _ => query.OrderBy(p => p.Title)
            };
        }

        ProductsDataGrid.ItemsSource = new ObservableCollection<ProductItem>(query.ToList());
    }

    private void OnFilterChanged(object sender, RoutedEventArgs e)
    {
        if (!IsLoaded) return;
        ApplyCurrentFilters();
    }

    private void OnResetFiltersClick(object sender, RoutedEventArgs e)
    {
        SearchInput.Text = string.Empty;
        if (CategoryDropdown.Items.Count > 0) CategoryDropdown.SelectedIndex = 0;
        if (SupplierDropdown.Items.Count > 0) SupplierDropdown.SelectedIndex = 0;
        if (SortDropdown.Items.Count > 0) SortDropdown.SelectedIndex = 0;
        ApplyCurrentFilters();
    }

    private void OnProductSelectionChanged(object sender, SelectionChangedEventArgs e) { }

    private ProductItem? SelectedProduct => ProductsDataGrid.SelectedItem as ProductItem;

    private async void OnAddClick(object sender, RoutedEventArgs e)
    {
        var dialog = new ProductEditDialog(new ProductItem());
        if (dialog.ShowDialog() == true)
            await LoadProductsDataAsync();
    }

    private async void OnEditClick(object sender, RoutedEventArgs e)
    {
        if (SelectedProduct == null)
        {
            MessageBox.Show("Выберите товар.", "Внимание");
            return;
        }

        var editableCopy = new ProductItem
        {
            Id = SelectedProduct.Id,
            Code = SelectedProduct.Code,
            Title = SelectedProduct.Title,
            MeasureUnit = SelectedProduct.MeasureUnit,
            Cost = SelectedProduct.Cost,
            Vendor = SelectedProduct.Vendor,
            Producer = SelectedProduct.Producer,
            Group = SelectedProduct.Group,
            SalePercent = SelectedProduct.SalePercent,
            StockQuantity = SelectedProduct.StockQuantity,
            Details = SelectedProduct.Details,
            ImageFilename = SelectedProduct.ImageFilename
        };

        var dialog = new ProductEditDialog(editableCopy);
        if (dialog.ShowDialog() == true)
            await LoadProductsDataAsync();
    }

    private async void OnDeleteClick(object sender, RoutedEventArgs e)
    {
        if (SelectedProduct == null)
        {
            MessageBox.Show("Выберите товар.", "Внимание");
            return;
        }

        if (MessageBox.Show($"Удалить товар «{SelectedProduct.Title}»?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            return;

        try
        {
            await ProductRepository.DeleteProductAsync(SelectedProduct.Id);
            await LoadProductsDataAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Не удалось удалить: {ex.Message}", "Ошибка");
        }
    }
}