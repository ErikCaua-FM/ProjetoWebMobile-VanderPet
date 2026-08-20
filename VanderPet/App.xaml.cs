using Microsoft.Extensions.DependencyInjection;
using Microsoft.Windows.Widgets.Providers;

namespace VanderPet
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new NavigationPage(new Views.frmPrincipal());
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = base.CreateWindow(activationState);
            window.Height = 812;
            window.Width = 375;
            return window;
        }
    }
}