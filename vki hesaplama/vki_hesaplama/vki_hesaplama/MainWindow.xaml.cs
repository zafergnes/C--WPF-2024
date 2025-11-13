using Microsoft.SqlServer.Server;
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

namespace vki_hesaplama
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
            //Boy Kilo hesapla vki bul
            //VKİ hesaplama formülü: Vücut Kitle İndeksi (VKİ) = Kilo/boy² (boyun karesi) şeklindedir.
            //Düşük Kilolu :18.5'dan az.
            //Sağlıklı aralık: 18,5 ila 24,9.
            //Fazla kilolu: 25 ila 29.9.
            //1.sınıf obezite: 30 - 34.9.
            //2.sınıf obezite: 35 - 39.9.
            //3.sınıf obezite: 40’ın üzerinde.

            double b, k ,sonuc;
            b = Convert.ToDouble(txtBoy.Text);
            k = Convert.ToDouble(txtKilo.Text);

            sonuc = k / (b*b);

            if (sonuc < 18.5 ) tbSonuc.Text = "Düşük Kilolu";
            else if (sonuc >= 18.5 && sonuc<25) tbSonuc.Text = "Sağlıklı Aralık";
            else if (sonuc >= 25 && sonuc<30) tbSonuc.Text = "Fazla Kilolu";
            else if (sonuc >= 30 && sonuc<35) tbSonuc.Text = "1.Sınıf Obezite";
            else if (sonuc >= 35 && sonuc<40) tbSonuc.Text = "2.Sınıf Obezite";
            else if (sonuc > 40) tbSonuc.Text = "3.Sınıf Obezite";




        }
    }
}
