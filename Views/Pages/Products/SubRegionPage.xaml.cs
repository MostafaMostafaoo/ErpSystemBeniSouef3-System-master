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
    /// Interaction logic for SubRegionPage.xaml
    /// </summary>
    public partial class SubRegionPage : Page
    {
        ObservableCollection<SubRegion> observalSubRegion = new ObservableCollection<SubRegion>();
        ObservableCollection<MainRegions> observalMainRegions = new ObservableCollection<MainRegions>();

        List<string> mainRegionNameslist = new List<string>();
        public SubRegionPage()
        {
            InitializeComponent();
            SeedDefaultRegions();
            SeedSubRegions();

            cb_MainRegionName.ItemsSource = returnListOfNamesByObserv();
            cb_MainRegionName.SelectedIndex = 0; // اختيار أول عنصر
            dgSubRegions.ItemsSource = observalSubRegion;

        }

        private List<string> returnListOfNamesByObserv()
        {
            foreach (var item in observalMainRegions)
            {
                mainRegionNameslist.Add(item.MainRegionName);
            }

            return mainRegionNameslist;
        }
        private void SeedSubRegions()
        {
            List<SubRegion> subRegions = new List<SubRegion>
        {
            new SubRegion { Id = 1, subRegionName = "مدينة نصر", MainRegionName = "القاهرة", MainRegionId = 1 },
            new SubRegion { Id = 2, subRegionName = "المعادي", MainRegionName = "القاهرة", MainRegionId = 1 },
            new SubRegion { Id = 3, subRegionName = "الدقي", MainRegionName = "الجيزة", MainRegionId = 2 },
            new SubRegion { Id = 4, subRegionName = "الهرم", MainRegionName = "الجيزة", MainRegionId = 2 },
            new SubRegion { Id = 5, subRegionName = "محرم بك", MainRegionName = "الإسكندرية", MainRegionId = 3 },
            new SubRegion { Id = 6, subRegionName = "العجمي", MainRegionName = "الإسكندرية", MainRegionId = 3 },
            new SubRegion { Id = 7, subRegionName = "طلخا", MainRegionName = "المنصورة", MainRegionId = 4 },
            new SubRegion { Id = 8, subRegionName = "شبرا بابل", MainRegionName = "طنطا", MainRegionId = 5 },
            new SubRegion { Id = 9, subRegionName = "الفشن", MainRegionName = "بني سويف", MainRegionId = 6 },
            new SubRegion { Id = 10, subRegionName = "ديروط", MainRegionName = "أسيوط", MainRegionId = 7 }
        };

            foreach (var subregion in subRegions)
                observalSubRegion.Add(subregion);
        }

        private void SeedDefaultRegions()
        {
            var defaults = new[]
            {
                new MainRegions { Id = 1, MainRegionName = "القاهرة", start_Number = 1 },
                new MainRegions { Id = 2, MainRegionName = "الجيزة", start_Number = 100 },
                new MainRegions { Id = 3, MainRegionName = "الإسكندرية", start_Number = 200 },
                new MainRegions { Id = 4, MainRegionName = "المنصورة", start_Number = 300 },
                new MainRegions { Id = 5, MainRegionName = "طنطا", start_Number = 400 },
                new MainRegions { Id = 6, MainRegionName = "بني سويف", start_Number = 500 },
                new MainRegions { Id = 7, MainRegionName = "أسيوط", start_Number = 600 },
                new MainRegions { Id = 8, MainRegionName = "سوهاج", start_Number = 700 },
                new MainRegions { Id = 9, MainRegionName = "الأقصر", start_Number = 800 },
                new MainRegions { Id = 10, MainRegionName = "أسوان", start_Number = 900 },


            };

            foreach (var region in defaults)
                observalMainRegions.Add(region);
        }


        private void BackBtn_Click(object sender, RoutedEventArgs e)
        {
            var regionsPage = new Version3OfERP21_8System.Views.Pages.Products.RegionsPage();
            MainWindowViewModel.MainWindow.Frame.NavigationService.Navigate(regionsPage);

        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgSubRegions.SelectedItem is SubRegion SubRegion)
            {
                observalSubRegion.Remove(SubRegion);
                MessageBox.Show("تم الحذف");
            }
            else
            {
                MessageBox.Show("من فضلك اختر صف قبل الحذف");
            }
        }
         
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            string regionName = cb_MainRegionName.Text;
            string subRegionName = txtSbuRegionStartNumber.Text;
            int lastId = observalSubRegion.LastOrDefault()?.Id ?? 0;

            if (!string.IsNullOrEmpty(regionName) && !string.IsNullOrEmpty(subRegionName))
            {
                SubRegion InputMainRegions = new SubRegion()
                {
                    Id = lastId + 1,
                    MainRegionName = regionName,
                    subRegionName = subRegionName
                };

                observalSubRegion.Add(InputMainRegions);
                MessageBox.Show("تم الإضافة");
            }
            else
            {
                MessageBox.Show("من فضلك ادخل بيانات صحيحة");
            }
        }

         
    }
}
