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

namespace listbox_kullanimi_4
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
        /*
         soru açıklama
         soldan veri seçmeden sağa aktar derse  önce veri seç
         sağdan veri seçmeden sola aktar derse  önce veri seç
        
         soldan veri seçip sağa aktar derse soldakini sağa aktarsın(soldan sil sağa ekle)
         sağdan veri seçip sola aktar derse sağdakini sola aktarsın(sağdan sil sola ekle)
        
         */
        private void btnsolaaktar_Click(object sender, RoutedEventArgs e)
        {
            if(lbsag.SelectedIndex == -1)
            {
                MessageBox.Show("Öncelikle sağ listboxdan seçiniz");
                return;
            }

            string secilimetin = (lbsag.SelectedItem as ListBoxItem).Content.ToString();
            //lbsol.Items.Add(secilimetin);
            lbsol.Items.Add(new ListBoxItem { Content = secilimetin });

            lbsag.Items.RemoveAt(lbsag.SelectedIndex);
        }

        private void btnsagaaktar_Click(object sender, RoutedEventArgs e)
        {
            if (lbsol.SelectedIndex == -1)
            {
                MessageBox.Show("Öncelikle sol listboxdan seçiniz");
                return;
            }

            string secilimetin = (lbsol.SelectedItem as ListBoxItem).Content.ToString();
            //lbsag.Items.Add(secilimetin);
            lbsag.Items.Add(new ListBoxItem { Content = secilimetin });

            lbsol.Items.RemoveAt(lbsol.SelectedIndex);
        }
    }
}
