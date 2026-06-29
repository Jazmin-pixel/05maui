using Microsoft.Extensions.DependencyInjection;

namespace Ejercicio05Jazmin
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new NavigationPage(new PaginaUno());
        }


    }
}