using MyFileWpf.Models;
using Newtonsoft.Json;
using System.IO;
using System.Runtime.Intrinsics.X86;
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

namespace MyFileWpf
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnWriteFile_Click(object sender, RoutedEventArgs e)
        {
            //MessageBox.Show("Write File button clicked");
            string filePath = "cityes.txt";
            CityModel kiyiv = new CityModel()
            {
                Name = "Київ",
                Image = 
                "https://faktypro.com.ua/uploads/img/23-cikavih-faktu-pro-kiyiv.jpg",
                Population = 2967000,
                Area = 839.0
            };

            CityModel rivne = new CityModel()
            {
                Name = "Рівне",
                Image =
                "https://www.ukraine-is.com/wp-content/uploads/2018/05/%D0%A0%D1%96%D0%B2%D0%BD%D0%B5.jpg",
                Population = 243873,
                Area = 63.0
            };

            CityModel zaporizhya = new CityModel()
            {
                Name = "Запоріжжя",
                Image =
                "https://zp.gov.ua/upload/editor/prospekt-sobornyj.jpg",
                Population = 710052,
                Area = 334.0
            };

            var list = new List<CityModel>() { kiyiv, rivne, zaporizhya };
            
            string json = JsonConvert.SerializeObject(list);
            File.WriteAllText(filePath, json, Encoding.UTF8);
        }

        private void btnReadFile_Click(object sender, RoutedEventArgs e)
        {
            string filePath = "cityes.txt";
            string json = File.ReadAllText(filePath, Encoding.UTF8);
            List<CityModel> cities = JsonConvert.DeserializeObject<List<CityModel>>(json);
            dataGridCities.ItemsSource = cities;
        }
    }
}