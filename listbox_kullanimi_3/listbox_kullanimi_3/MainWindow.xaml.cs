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

namespace listbox_kullanimi_3
{
    /// <summary>
    /// MainWindow.xaml etkileşim mantığı
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            List<TodoItem> items = new List<TodoItem>();
            items.Add(new TodoItem() { Title = "Görsel 3", Completed = 50 });
            items.Add(new TodoItem() { Title = "Veri Tabanı", Completed = 100 });
            items.Add(new TodoItem() { Title = "Mobil Prog", Completed = 30 });
            items.Add(new TodoItem() { Title = "Türkçe", Completed = 100 });
           
            lbVeriler.ItemsSource = items;
        }
    }


    public class TodoItem
    {
        public string Title { get; set; }
        public int Completed { get; set; }
       
    }
}
