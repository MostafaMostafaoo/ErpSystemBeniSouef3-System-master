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
using Version3OfERP21_8System.ViewModel;
using Version3OfERP21_8System.Views.Pages.RepresentativeAndCollector;

namespace Version3OfERP21_8System.Views.Pages.Invoices_and_supplier
{
    /// <summary>
    /// Interaction logic for Invoices.xaml
    /// </summary>
    public partial class Invoices : Page
    {
        public Invoices()
        {
            InitializeComponent();
        }


        private void BackBtn_Click(object sender, RoutedEventArgs e)
        {
            var Dashboard = new Version3OfERP21_8System.Views.Pages.Products.Dashboard();
            MainWindowViewModel.MainWindow.Frame.NavigationService.Navigate(Dashboard);

        }




        private void Cashinvoice_Click(object sender, RoutedEventArgs e)
        {
            var CashinvoicePage = new Cashinvoice();
            MainWindowViewModel.MainWindow.Frame.NavigationService.Navigate(CashinvoicePage);

        }

        private void Dueinvoice_Click(object sender, RoutedEventArgs e)
        {
            var DueinvoicePage = new Due_bills();
            MainWindowViewModel.MainWindow.Frame.NavigationService.Navigate(DueinvoicePage);

        }


        private void Return_to_supplier_Click(object sender, RoutedEventArgs e)
        {
            var Return_to_supplierPage = new Return_to_supplier();
            MainWindowViewModel.MainWindow.Frame.NavigationService.Navigate(Return_to_supplierPage);

        }


        private void ruin_Click(object sender, RoutedEventArgs e)
        {
            var ruinPage = new ruin();
            MainWindowViewModel.MainWindow.Frame.NavigationService.Navigate(ruinPage);

        }


        private void Suppliers_cash(object sender, RoutedEventArgs e)
        {
            var Suppliers_cashPage = new Suppliers_cash();
            MainWindowViewModel.MainWindow.Frame.NavigationService.Navigate(Suppliers_cashPage);

        }


        private void Supplier_accounts(object sender, RoutedEventArgs e)
        {
            var Supplier_accountsPage = new Supplier_accounts();
            MainWindowViewModel.MainWindow.Frame.NavigationService.Navigate(Supplier_accountsPage);

        }



        private void Stores(object sender, RoutedEventArgs e)
        {
            var StoresPage = new Stores();
            MainWindowViewModel.MainWindow.Frame.NavigationService.Navigate(StoresPage);

        }
    }
}
