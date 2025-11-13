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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ucgen_cesidi
{
    /// <summary>
    /// MainWindow.xaml etkileşim mantığı
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnHesapla_Click(object sender, RoutedEventArgs e)
        {
            // kenar uzunluklarına göre üçgen çeşitlerini bul

            double k1, k2, k3;
            k1 = Convert.ToDouble(txtKenar1.Text);
            k2 = Convert.ToDouble(txtKenar2.Text);
            k3 = Convert.ToDouble(txtKenar3.Text);

            if(k1==k2 && k2 == k3)
            {
                tbSonuc.Text = "Eşkenar Üçgen";
            }
            else if (k1 != k2 && k2 != k3 && k1 != k3)
            {
                tbSonuc.Text = "Çeşitkenar Üçgen";
            }
            else
            {
                tbSonuc.Text = "İkizkenar Üçgen";
            }
        }
    }
}
