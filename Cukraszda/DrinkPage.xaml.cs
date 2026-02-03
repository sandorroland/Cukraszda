using Cukraszda.Models;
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

namespace Cukraszda
{
    /// <summary>
    /// Interaction logic for DrinkPage.xaml
    /// </summary>
    public partial class DrinkPage : Window
    {
        public DrinkPage()
        {
            InitializeComponent();
        }
        public DrinkPage(List<Cake> cakes)
        {
            InitializeComponent();

            for (int i = 0; i < cakes.Count; i++)
            {
                CheckBox checkBox = new CheckBox();
                checkBox.Content = $"{cakes[i].Name}({cakes[i].Price})";
                checkBox.Name = $"cbx{cakes[0].Name.Replace(" ","")}";
                checkBox.Margin = new Thickness(30,10,0,10);

                stpName.Children.Add(checkBox);
            }
            
        }

        private void btnOrder_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
