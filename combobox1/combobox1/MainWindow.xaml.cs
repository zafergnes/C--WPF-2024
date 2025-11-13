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

namespace combobox1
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
            if(txtVeri.Text != "")
            {
                cbVeriler.Items.Add(txtVeri.Text);
                txtVeri.Text = "";
                //txtVeri.Clear();
            }
            else
            {
                MessageBox.Show("Önce veri giriniz");
            }
        }

        private void btnSil_Click(object sender, RoutedEventArgs e)
        {
            if(cbVeriler.SelectedIndex != -1)
            {
               MessageBoxResult cevap =  MessageBox.Show(cbVeriler.SelectedItem.ToString() + "\nSilmek istediğinizden emin misiniz?",
                     "Silme Onayı", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);
          
                if(cevap == MessageBoxResult.Yes)
                {
                    cbVeriler.Items.RemoveAt(cbVeriler.SelectedIndex);
                }            
            }
            else
            {
                MessageBox.Show("Önce veri seçiniz");
            }
        }

        private void btnGuncelle_Click(object sender, RoutedEventArgs e)
        {
            if(txtVeri.Text != "" && cbVeriler.SelectedIndex != -1)
            {
                cbVeriler.Items[cbVeriler.SelectedIndex] = txtVeri.Text;
                txtVeri.Clear();
            }
            else
            {
                MessageBox.Show("Yeni değer girilmeli ve güncellenecek veri seçilmeli");
            }
        }
    }
}
