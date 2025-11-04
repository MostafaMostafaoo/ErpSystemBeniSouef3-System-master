using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using Version3OfERP21_8System.Models;
using Version3OfERP21_8System.ViewModel;

namespace Version3OfERP21_8System.Views.Pages.Products
{
    /// <summary>
    /// Interaction logic for productsPages.xaml
    /// </summary>
    public partial class productsPages : Page
    {
        ObservableCollection<Product> LargeobservProductsList = new ObservableCollection<Product>();
        ObservableCollection<Product> observProductsList = new ObservableCollection<Product>();
        List<string> productNames = new List<string>();
        public productsPages()
        {
            InitializeComponent();
            Seedproducts();
            cb_type.ItemsSource = productNames;
            cb_type.SelectedIndex = 0; // اختيار أول عنصر

            DataGrid.ItemsSource = observProductsList;
        }

        private void Seedproducts()
        {
            LargeobservProductsList = new ObservableCollection<Product>
            {
                new Product { Id = 1, Name = "سكر أبيض", Type = "مواد غذائية", Percentage_Representative = 5, Main_purchase_price = 150, Sale_purchase_price = 145 },
                new Product { Id = 2, Name = "أرز بسمتي", Type = "مواد غذائية", Percentage_Representative = 4, Main_purchase_price = 200, Sale_purchase_price = 195 },
                new Product { Id = 3, Name = "زيت ذرة", Type = "زيوت", Percentage_Representative = 3.5, Main_purchase_price = 250, Sale_purchase_price = 240 },
                new Product { Id = 4, Name = "شاي أخضر", Type = "مشروبات", Percentage_Representative = 6, Main_purchase_price = 100, Sale_purchase_price = 95 },
                new Product { Id = 5, Name = "قهوة عربية", Type = "مشروبات", Percentage_Representative = 5.5, Main_purchase_price = 180, Sale_purchase_price = 175 },
                new Product { Id = 6, Name = "عصير برتقال", Type = "مشروبات", Percentage_Representative = 4.5, Main_purchase_price = 80, Sale_purchase_price = 75 },
                new Product { Id = 7, Name = "دقيق فاخر", Type = "مواد غذائية", Percentage_Representative = 3, Main_purchase_price = 120, Sale_purchase_price = 115 },
                new Product { Id = 8, Name = "عدس أصفر", Type = "بقوليات", Percentage_Representative = 4, Main_purchase_price = 140, Sale_purchase_price = 135 },
                new Product { Id = 9, Name = "فول مجروش", Type = "بقوليات", Percentage_Representative = 4.2, Main_purchase_price = 130, Sale_purchase_price = 125 },
                new Product { Id = 10, Name = "عسل نحل", Type = "مواد غذائية", Percentage_Representative = 6.5, Main_purchase_price = 300, Sale_purchase_price = 290 },
                new Product { Id = 11, Name = "مكرونة إسباجيتي", Type = "مواد غذائية", Percentage_Representative = 3.5, Main_purchase_price = 90, Sale_purchase_price = 85 },
                new Product { Id = 12, Name = "مكرونة أقلام", Type = "مواد غذائية", Percentage_Representative = 3.5, Main_purchase_price = 88, Sale_purchase_price = 83 },
                new Product { Id = 13, Name = "حمص", Type = "بقوليات", Percentage_Representative = 4, Main_purchase_price = 150, Sale_purchase_price = 145 },
                new Product { Id = 14, Name = "فاصوليا بيضاء", Type = "بقوليات", Percentage_Representative = 4, Main_purchase_price = 160, Sale_purchase_price = 155 },
                new Product { Id = 15, Name = "شاي أسود", Type = "مشروبات", Percentage_Representative = 6, Main_purchase_price = 95, Sale_purchase_price = 90 },
                new Product { Id = 16, Name = "عصير مانجو", Type = "مشروبات", Percentage_Representative = 4.5, Main_purchase_price = 85, Sale_purchase_price = 80 },
                new Product { Id = 17, Name = "جبنة بيضاء", Type = "ألبان", Percentage_Representative = 5, Main_purchase_price = 220, Sale_purchase_price = 210 },
                new Product { Id = 18, Name = "جبنة رومى", Type = "ألبان", Percentage_Representative = 5.2, Main_purchase_price = 250, Sale_purchase_price = 240 },
                new Product { Id = 19, Name = "لبن كامل الدسم", Type = "ألبان", Percentage_Representative = 4.8, Main_purchase_price = 110, Sale_purchase_price = 105 },
                new Product { Id = 20, Name = "لبن خالي الدسم", Type = "ألبان", Percentage_Representative = 4.8, Main_purchase_price = 108, Sale_purchase_price = 103 },
                new Product { Id = 21, Name = "زيت عباد الشمس", Type = "زيوت", Percentage_Representative = 3.5, Main_purchase_price = 240, Sale_purchase_price = 230 },
                new Product { Id = 22, Name = "زيت زيتون", Type = "زيوت", Percentage_Representative = 4, Main_purchase_price = 350, Sale_purchase_price = 340 },
                new Product { Id = 23, Name = "صلصة طماطم", Type = "مواد غذائية", Percentage_Representative = 3.2, Main_purchase_price = 70, Sale_purchase_price = 65 },
                new Product { Id = 24, Name = "كاتشب", Type = "مواد غذائية", Percentage_Representative = 3.2, Main_purchase_price = 75, Sale_purchase_price = 70 },
                new Product { Id = 25, Name = "مايونيز", Type = "مواد غذائية", Percentage_Representative = 3.5, Main_purchase_price = 90, Sale_purchase_price = 85 },
                new Product { Id = 26, Name = "مياه معدنية صغيرة", Type = "مشروبات", Percentage_Representative = 2, Main_purchase_price = 20, Sale_purchase_price = 18 },
                new Product { Id = 27, Name = "مياه معدنية كبيرة", Type = "مشروبات", Percentage_Representative = 2, Main_purchase_price = 35, Sale_purchase_price = 33 },
                new Product { Id = 28, Name = "بيبسي", Type = "مشروبات", Percentage_Representative = 3, Main_purchase_price = 50, Sale_purchase_price = 48 },
                new Product { Id = 29, Name = "كوكاكولا", Type = "مشروبات", Percentage_Representative = 3, Main_purchase_price = 50, Sale_purchase_price = 48 },
                new Product { Id = 30, Name = "سبرايت", Type = "مشروبات", Percentage_Representative = 3, Main_purchase_price = 50, Sale_purchase_price = 48 },
                new Product { Id = 31, Name = "فانتا", Type = "مشروبات", Percentage_Representative = 3, Main_purchase_price = 50, Sale_purchase_price = 48 },
                new Product { Id = 32, Name = "بسكويت سادة", Type = "حلويات", Percentage_Representative = 4, Main_purchase_price = 40, Sale_purchase_price = 38 },
                new Product { Id = 33, Name = "بسكويت بالشوكولاتة", Type = "حلويات", Percentage_Representative = 4, Main_purchase_price = 45, Sale_purchase_price = 42 },
                new Product { Id = 34, Name = "شوكولاتة بالحليب", Type = "حلويات", Percentage_Representative = 4.5, Main_purchase_price = 60, Sale_purchase_price = 55 },
                new Product { Id = 35, Name = "شوكولاتة داكنة", Type = "حلويات", Percentage_Representative = 4.5, Main_purchase_price = 65, Sale_purchase_price = 60 },
                new Product { Id = 36, Name = "لبان بالنعناع", Type = "حلويات", Percentage_Representative = 3, Main_purchase_price = 15, Sale_purchase_price = 12 },
                new Product { Id = 37, Name = "لبان بالفراولة", Type = "حلويات", Percentage_Representative = 3, Main_purchase_price = 15, Sale_purchase_price = 12 },
                new Product { Id = 38, Name = "عصير تفاح", Type = "مشروبات", Percentage_Representative = 4.5, Main_purchase_price = 85, Sale_purchase_price = 80 },
                new Product { Id = 39, Name = "عصير أناناس", Type = "مشروبات", Percentage_Representative = 4.5, Main_purchase_price = 85, Sale_purchase_price = 80 },
                new Product { Id = 40, Name = "عصير جوافة", Type = "مشروبات", Percentage_Representative = 4.5, Main_purchase_price = 85, Sale_purchase_price = 80 },
                new Product { Id = 41, Name = "تمر", Type = "مواد غذائية", Percentage_Representative = 5, Main_purchase_price = 250, Sale_purchase_price = 245 },
                new Product { Id = 42, Name = "تونة", Type = "معلبات", Percentage_Representative = 3.5, Main_purchase_price = 120, Sale_purchase_price = 115 },
                new Product { Id = 43, Name = "سردين", Type = "معلبات", Percentage_Representative = 3.5, Main_purchase_price = 110, Sale_purchase_price = 105 },
                new Product { Id = 44, Name = "فطر معلب", Type = "معلبات", Percentage_Representative = 3.5, Main_purchase_price = 150, Sale_purchase_price = 145 },
                new Product { Id = 45, Name = "ذرة معلبة", Type = "معلبات", Percentage_Representative = 3.5, Main_purchase_price = 140, Sale_purchase_price = 135 },
                new Product { Id = 46, Name = "خل أبيض", Type = "مواد غذائية", Percentage_Representative = 2.5, Main_purchase_price = 60, Sale_purchase_price = 55 },
                new Product { Id = 47, Name = "خل تفاح", Type = "مواد غذائية", Percentage_Representative = 2.5, Main_purchase_price = 65, Sale_purchase_price = 60 },
                new Product { Id = 48, Name = "عطر ورد", Type = "عطور", Percentage_Representative = 10, Main_purchase_price = 500, Sale_purchase_price = 480 },
                new Product { Id = 49, Name = "عطر مسك", Type = "عطور", Percentage_Representative = 10, Main_purchase_price = 550, Sale_purchase_price = 530 },
                new Product { Id = 50, Name = "عطر عنبر", Type = "عطور", Percentage_Representative = 10, Main_purchase_price = 600, Sale_purchase_price = 580 }
            };
            productNames = new List<string>() { "مواد غذائية", "بقوليات ", "مشروبات", "ألبان", "حلويات" };

            observProductsList = new ObservableCollection<Product>
            {
                new Product { Id = 1, Name = "سكر أبيض", Type = "مواد غذائية", Percentage_Representative = 5, Main_purchase_price = 150, Sale_purchase_price = 145 },
                new Product { Id = 2, Name = "أرز بسمتي", Type = "مواد غذائية", Percentage_Representative = 4, Main_purchase_price = 200, Sale_purchase_price = 195 },
                new Product { Id = 3, Name = "زيت ذرة", Type = "زيوت", Percentage_Representative = 3.5, Main_purchase_price = 250, Sale_purchase_price = 240 },
                new Product { Id = 4, Name = "شاي أخضر", Type = "مشروبات", Percentage_Representative = 6, Main_purchase_price = 100, Sale_purchase_price = 95 },
                new Product { Id = 5, Name = "قهوة عربية", Type = "مشروبات", Percentage_Representative = 5.5, Main_purchase_price = 180, Sale_purchase_price = 175 },
                new Product { Id = 6, Name = "عصير برتقال", Type = "مشروبات", Percentage_Representative = 4.5, Main_purchase_price = 80, Sale_purchase_price = 75 },
                new Product { Id = 7, Name = "دقيق فاخر", Type = "مواد غذائية", Percentage_Representative = 3, Main_purchase_price = 120, Sale_purchase_price = 115 },
                new Product { Id = 8, Name = "عدس أصفر", Type = "بقوليات", Percentage_Representative = 4, Main_purchase_price = 140, Sale_purchase_price = 135 },
                new Product { Id = 9, Name = "فول مجروش", Type = "بقوليات", Percentage_Representative = 4.2, Main_purchase_price = 130, Sale_purchase_price = 125 },
                new Product { Id = 10, Name = "عسل نحل", Type = "مواد غذائية", Percentage_Representative = 6.5, Main_purchase_price = 300, Sale_purchase_price = 290 },
          };



        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {

            if (
                string.IsNullOrWhiteSpace(ProductName.Text) || 
               !int.TryParse(RepresentivePercentage.Text, out int startNumber) ||
               !int.TryParse(mainPrice.Text, out int mainPrice2) ||
               !int.TryParse(subValuePrice.Text, out int subValuePrice2))
            {
                MessageBox.Show("من فضلك ادخل بيانات صحيحة");
                return;
            }

            string percent = RepresentivePercentage.Text;
            string scbPri = subValuePrice.Text;
            string mainPri = mainPrice.Text;
            int lastId = observProductsList.LastOrDefault()?.Id ?? 0;
            Product InputProduct = new Product()
            {
                Id = lastId + 1,
                Name = ProductName.Text,
                Main_purchase_price = double.TryParse(mainPri, out double mainP) ? mainP : 0,
                Percentage_Representative = double.TryParse(percent, out double p) ? p : 0,
                Sale_purchase_price = double.TryParse(scbPri, out double subp) ? subp : 0,
                Type = cb_type.SelectedItem?.ToString(),
            };
            observProductsList.Add(InputProduct);

        }

        private void DeleteButton_Click_1(object sender, RoutedEventArgs e)
        {
            if (DataGrid.SelectedItem is Product Product)
            {
                observProductsList.Remove(Product);
                MessageBox.Show("تم الحذف");
            }
            else
            {
                MessageBox.Show("من فضلك اختر صف قبل الحذف");
            }
        }

        private void BackBtn_Click(object sender, RoutedEventArgs e)
        {

            var Dashboard = new Version3OfERP21_8System.Views.Pages.Products.Dashboard();
            MainWindowViewModel.MainWindow.Frame.NavigationService.Navigate(Dashboard);

        }
    }
}
