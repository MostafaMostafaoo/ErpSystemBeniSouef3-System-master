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

namespace Version3OfERP21_8System.Views.Pages.RepresentativeAndCollector
{
    /// <summary>
    /// Interaction logic for SuppliersPage.xaml
    /// </summary>
    public partial class SuppliersPage : Page
    {
        ObservableCollection<Suppliers> observalCollectorRegions = new();
        public SuppliersPage()
        {
            InitializeComponent();
            SeedDefaultRegions();
            dgCollectors.ItemsSource = observalCollectorRegions;
        }


        private void SeedDefaultRegions()
        {
            var suppliers = new List<Suppliers>
            {
                new Suppliers { Id = 1, Name = "أحمد علي" },
                new Suppliers { Id = 2, Name = "محمد حسن" },
                new Suppliers { Id = 3, Name = "خالد عبد الله" },
                new Suppliers { Id = 4, Name = "عمرو إبراهيم" },
                new Suppliers { Id = 5, Name = "محمود يوسف" },
                new Suppliers { Id = 6, Name = "حسين سعيد" },
                new Suppliers { Id = 7, Name = "طارق مصطفى" },
                new Suppliers { Id = 8, Name = "مصطفى كامل" },
                new Suppliers { Id = 9, Name = "سامح فؤاد" },
                new Suppliers { Id = 10,Name = "ياسر عبد الحميد" }
            };

            foreach (var supplier in suppliers)
                observalCollectorRegions.Add(supplier);
        }


        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {

        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {

        }

        private void BackBtn_Click(object sender, RoutedEventArgs e)
        {
            var Dashboard = new RepresentativeAndCollectorPage();
            MainWindowViewModel.MainWindow.Frame.NavigationService.Navigate(Dashboard);

        }
    }
}
