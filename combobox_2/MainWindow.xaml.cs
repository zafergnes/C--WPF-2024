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

namespace combobox_2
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

        private void btnEkle_Click(object sender, RoutedEventArgs e)
        {
            int bardak = 0;
            if (txtVeri.Text != "")
            {
                for (int i = 0; i < lbVeriler.Items.Count; i++)
                {

                    if (lbVeriler.Items[i].ToString().ToLower().Contains(txtVeri.Text))
                    {
                        bardak = 1;
                        break;
                    }
                }


                if (bardak == 0)
                    lbVeriler.Items.Add(txtVeri.Text);
                else
                    MessageBox.Show("Bu veri daha önceden eklenmiş");
            }
            else
                MessageBox.Show("Boş veri eklenemez");
        }

        private void btnSil_Click(object sender, RoutedEventArgs e)
        {
            if (lbVeriler.SelectedIndex > -1)
                lbVeriler.Items.RemoveAt(lbVeriler.SelectedIndex);
            else
                MessageBox.Show("Lütfen bir satır seçiniz");
        }

        private void btnGuncelle_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
