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

namespace vucut_kitle_index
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
        int virgul_kontrol_et(string deger)
        {
            if (deger.Contains(",") == false)
            {
                MessageBox.Show("nokta yerine virgül yazılmalı");
                return -1;
            }
            else
            {
                return 1;
            }
        }
    private void btnHesapla_Click(object sender, RoutedEventArgs e)
        {
            /*
             VKİ hesaplama formülü: Vücut Kitle İndeksi (VKİ) = Kilo/boy² (boyun karesi) şeklindedir.

                Örneğin; 70 kilogram ağırlığındaki bir kişinin boyu 1.75 metre ise boy kilo endeksi şu şekilde hesaplanabilir:

                VKİ = 70 / (1,75 x 1,75) = 22.86

                Aşağıda yer alan ve VKİ hesaplama sonucunda elde edilen boy kilo endeksi değerleri farklı kilo tiplerini sınıflarını ifade eder:

                Düşük Kilolu :18.5'dan az.
                Sağlıklı aralık: 18,5 ila 24,9.
                Fazla kilolu: 25 ila 29.9.
                1. sınıf obezite: 30-34.9.
                2. sınıf obezite: 35-39.9.
                3. sınıf obezite: 40’ın üzerinde.
             not : boy textbox nesnesine , virgül girilmesi şart
            bunu kontrol etttir. nokta . girerse işlem yaptırma
             
             */
            double kilo, boy, vki;

            int s= virgul_kontrol_et(txtboy.Text);
            int s1= virgul_kontrol_et(txtkilo.Text);

            if (s == -1 || s1 == -1) return;

            kilo = Convert.ToDouble(txtkilo.Text);
            boy = Convert.ToDouble(txtboy.Text);

            vki = kilo / (boy * boy);

            if (vki < 18.5) tbSonuc.Text = "Düşük kilolu";
            else if (vki >= 18.5 && vki<25) tbSonuc.Text = "Sağlıklı aralık";
            else if (vki >= 25 && vki<30) tbSonuc.Text = "Fazla kilolu";
            else if (vki >= 30 && vki<35) tbSonuc.Text = "1. sınıf obezite";
            else if (vki >= 35 && vki<40) tbSonuc.Text = "2. sınıf obezite";
            else if (vki >= 40 ) tbSonuc.Text = "3. sınıf obezite";
            
        }
    }
}
