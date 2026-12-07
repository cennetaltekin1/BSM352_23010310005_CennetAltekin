using Microsoft.Extensions.DependencyInjection;

namespace BSM352_23010310005_CennetAltekin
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