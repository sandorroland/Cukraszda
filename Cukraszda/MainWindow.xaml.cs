using Cukraszda.Models;
using Microsoft.Win32;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Cukraszda
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Cake> cakes = new List<Cake>();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void miOpen_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd=new OpenFileDialog();
            try
            {
                if(ofd.ShowDialog()==true)
                {
                    StreamReader sr=new StreamReader(ofd.FileName);
                    while(!sr.EndOfStream)
                    {
                        cakes.Add(new Cake(sr.ReadLine()));
                    }
                    sr.Close();
                    MessageBox.Show("Sikeres beolvasás");
                    miCake.IsEnabled = true;
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        private void miCake_Click(object sender, RoutedEventArgs e)
        {
            DrinkPage dp = new DrinkPage(cakes);
            dp.ShowDialog();
        }

        private void miAbout_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if(Keyboard.Modifiers==ModifierKeys.Control && e.Key==Key.O)
            {
                miOpen_Click(sender, e);
            }
            e.Handled = true;
        }
    }
}