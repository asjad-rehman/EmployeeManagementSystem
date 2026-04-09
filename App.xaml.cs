using EmployeeManagementSystem.Services;
using EmployeeManagementSystem.Views;
using Microsoft.Maui.Controls;

namespace EmployeeManagementSystem
{
    public partial class App : Application
    {
        private static DatabaseService? database;
        public static DatabaseService Database => database ??= new DatabaseService();

        public App()
        {
            InitializeComponent();
            MainPage = new NavigationPage(new LoginView());
        }

        public static async Task NavigateToPage(Page page)
        {
            if (Current?.MainPage is NavigationPage navigationPage)
            {
                await navigationPage.PushAsync(page);
            }
        }

        public static async Task GoBack()
        {
            if (Current?.MainPage is NavigationPage navigationPage)
            {
                await navigationPage.PopAsync();
            }
        }

        public static Task LogoutAsync()
        {
            Preferences.Remove("CurrentUserSessionId");
            Preferences.Remove("CurrentUserEmail");
            Preferences.Remove("CurrentUserName");

            if (Current != null)
            {
                Current.MainPage = new NavigationPage(new LoginView());
            }
            return Task.CompletedTask;
        }
    }
}
