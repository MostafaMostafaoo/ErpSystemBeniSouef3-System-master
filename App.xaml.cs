using System.Configuration;
using System.Data;
using System.Windows;
using Version3OfERP21_8System.ViewModel;

namespace Version3OfERP21_8System
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {

            base.OnStartup(e);
            Version3OfERP21_8System.Views.Windows.MainWindow mainWindow = new Views.Windows.MainWindow();
            MainWindowViewModel mainWindowViewModel = new MainWindowViewModel();
            mainWindow.DataContext = mainWindowViewModel;
            mainWindowViewModel.setContext(mainWindow);
            var login = new Views.StartPageBeforeLogin();
            mainWindow.Frame.NavigationService.Navigate(login);

            //new DoctorDBHandler();
            //new StaffDBHandler();
            //new StudentDBHandler();
            //new ManagerDBHandler();

            mainWindow.Show();

        }


    }

}
