using Microsoft.Maui.Controls;

namespace assessment2526
{
    public partial class App : Application
    {
        [Obsolete]
        public App()
        {
            InitializeComponent();

            MainPage = new AppShell();
        }
    }
}