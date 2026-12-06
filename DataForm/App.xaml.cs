//using Xamarin.Forms;
//using Xamarin.Forms.Xaml;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Xaml;
namespace DataForm
{
    public partial class App : Application
    {
        public static string FilePath;
        public App()
        {
            InitializeComponent();

            MainPage = new AppShell();
        }

        public App(string filepath)
        {
            InitializeComponent();

            MainPage = new MainPage();
            FilePath = filepath;
        }

        protected override void OnStart()
        {
        }
        protected override void OnSleep()
        {
        }
        protected override void OnResume()
        {
        }
    }
}
