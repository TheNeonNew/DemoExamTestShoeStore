using DemoExamTestShoeStore.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace DemoExamTestShoeStore
{
    public partial class ListProducts : Window
    {
        public List<Product> Products { get; set; }

        public ListProducts(User user)
        {
            InitializeComponent();
            LoadProducts();
            DisplayProducts();
        }

        private void LoadProducts()
        {
            using (ApplicationContext context = new ApplicationContext())
            {
                Products = context.Products
                    .Include(p => p.IdProductCategoryNavigation)
                    .Include(p => p.IdManufacturerNavigation)
                    .Include(p => p.IdSupplierNavigation)
                    .ToList();
            }

            foreach (Product product in Products)
            {
                product.CleanField();
            }
        }

        private void DisplayProducts()
        {
            ProductsPanel.Children.Clear(); // Очистим панель, если перерисовываем

            foreach (var product in Products)
            {
                ProductView view = new ProductView(product);
                view.Margin = new Thickness(10);
                ProductsPanel.Children.Add(view);
            }
        }
    }
}