using System.Globalization;
using System.Windows;
using BuildMaterials.Models;
using BuildMaterials.Services;

namespace BuildMaterials.Views;

public partial class ProductEditDialog : Window
{
    private readonly ProductItem _product;

    public ProductEditDialog(ProductItem product)
    {
        InitializeComponent();
        _product = product;
        Title = product.Id == 0 ? "Товар — добавление" : "Товар — редактирование";

        CodeInput.Text = product.Code;
        TitleInput.Text = product.Title;
        UnitInput.Text = product.MeasureUnit;
        CostInput.Text = product.Cost.ToString(CultureInfo.InvariantCulture);
        VendorInput.Text = product.Vendor;
        ProducerInput.Text = product.Producer;
        CategoryInput.Text = product.Group;
        DiscountInput.Text = product.SalePercent.ToString();
        StockInput.Text = product.StockQuantity.ToString();
        DetailsInput.Text = product.Details;
        ImageInput.Text = product.ImageFilename;
    }

    private async void OnSaveClick(object sender, RoutedEventArgs e)
    {
        if (!decimal.TryParse(CostInput.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var cost) ||
            !int.TryParse(DiscountInput.Text, out var discount) ||
            !int.TryParse(StockInput.Text, out var stock))
        {
            MessageBox.Show("Проверьте числовые поля.", "Ошибка");
            return;
        }

        _product.Code = CodeInput.Text.Trim();
        _product.Title = TitleInput.Text.Trim();
        _product.MeasureUnit = UnitInput.Text.Trim();
        _product.Cost = cost;
        _product.Vendor = VendorInput.Text.Trim();
        _product.Producer = ProducerInput.Text.Trim();
        _product.Group = CategoryInput.Text.Trim();
        _product.SalePercent = discount;
        _product.StockQuantity = stock;
        _product.Details = DetailsInput.Text.Trim();
        _product.ImageFilename = ImageInput.Text.Trim();

        if (string.IsNullOrWhiteSpace(_product.Code) || string.IsNullOrWhiteSpace(_product.Title))
        {
            MessageBox.Show("Артикул и наименование обязательны.", "Ошибка");
            return;
        }

        try
        {
            await ProductRepository.SaveProductAsync(_product);
            DialogResult = true;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка");
        }
    }
}