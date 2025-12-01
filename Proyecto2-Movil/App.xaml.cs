namespace Proyecto2_Movil
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        MainPage = new NavigationPage(new Views.InicioPage());
        }
    }
}
