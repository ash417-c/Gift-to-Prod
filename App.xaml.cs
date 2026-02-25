using Gift_to_Prod.Pages;
using Microsoft.Extensions.DependencyInjection;

namespace Gift_to_Prod
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}