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

namespace combobox_1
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
        int yiyecek = 0, icecek = 0;
        private void cbYiyecek_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cbYiyecek.SelectedIndex == 0)
            {
                // a yiyecek
                tbSecilenyiyecek.Text = "10 Tl";
                yiyecek = 10;
            }
            else if(cbYiyecek.SelectedIndex == 1)
            {
                // b yiyecek
                tbSecilenyiyecek.Text = "20 Tl";
                yiyecek = 20;
            }
            else if (cbYiyecek.SelectedIndex == 2)
            {
                // c yiyecek
                tbSecilenyiyecek.Text = "30 Tl";
                yiyecek = 30;
            }
        }

        private void cbIcecek_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cbIcecek.SelectedIndex == 0)
            {
                // a icecek
                tbSecilenyiyecek.Text = "5 Tl";
                icecek = 5;
            }
            else if (cbIcecek.SelectedIndex == 1)
            {
                // b icecek
                tbSecilenyiyecek.Text = "10 Tl";
                icecek = 10;
            }
            else if (cbIcecek.SelectedIndex == 2)
            {
                // c icecek
                tbSecilenyiyecek.Text = "15 Tl";
                icecek = 15;
            }
        }

        private void btnSec_Click(object sender, RoutedEventArgs e)
        {
            tbsonuc.Text = "Toplam:" + (yiyecek + icecek).ToString();
        }
    }
}
