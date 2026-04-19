using InventoryMAUI.Models;
using System.Collections.ObjectModel;

namespace InventoryMAUI
{
    public partial class MainPage : ContentPage
    {
        private ObservableCollection<Product> products;

        public MainPage()
        {
            InitializeComponent();
            products = new ObservableCollection<Product>();
            productsCollection.ItemsSource = products;

            // Add sample data
            LoadSampleData();
        }

        private void LoadSampleData()
        {
            products.Add(new Product { Name = "Laptop", Category = "Electronics", Quantity = 15, Price = 999.99m });
            products.Add(new Product { Name = "Mouse", Category = "Electronics", Quantity = 50, Price = 29.99m });
            products.Add(new Product { Name = "Keyboard", Category = "Electronics", Quantity = 35, Price = 79.99m });
        }

        private async void BtnAdd_Clicked(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtCategory.Text) ||
                !int.TryParse(txtQuantity.Text, out int quantity) ||
                !decimal.TryParse(txtPrice.Text, out decimal price))
            {
                await DisplayAlertAsync("Validation Error", "Please fill all fields with valid data.", "OK");
                return;
            }

            products.Add(new Product
            {
                Name = txtName.Text,
                Category = txtCategory.Text,
                Quantity = quantity,
                Price = price
            });

            // Clear inputs
            txtName.Text = string.Empty;
            txtCategory.Text = string.Empty;
            txtQuantity.Text = string.Empty;
            txtPrice.Text = string.Empty;
            txtName.Focus();
        }
    }
}
