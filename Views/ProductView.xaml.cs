using DemoExamTestShoeStore.Models;
using Microsoft.EntityFrameworkCore.Query.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace DemoExamTestShoeStore
{
    /// <summary>
    /// Логика взаимодействия для ProductView.xaml
    /// </summary>
    public partial class ProductView : UserControl
    {
        public ProductView(Product product)
        {
            InitializeComponent();
            DataContext = product;
            Draw(product);
        }

        

        private void Draw (Product product)
        {
            if (product.CurrentDiscountProduct > 15)
            {
                Back.Background = new SolidColorBrush(Color.FromRgb(46, 139, 87));

            }
            if (product.CurrentDiscountProduct != 0)
            {
                Price.Foreground = new SolidColorBrush(Color.FromRgb(255, 0, 0));
                Price.TextDecorations = TextDecorations.Strikethrough;
            }

        }
    }
}
