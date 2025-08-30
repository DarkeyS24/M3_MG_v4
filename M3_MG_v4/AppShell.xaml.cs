namespace M3_MG_v4
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(MainPage), typeof(MainPage));
            Routing.RegisterRoute(nameof(CuidadorPage), typeof(CuidadorPage));
            Routing.RegisterRoute(nameof(IdosoPage), typeof(IdosoPage));
            Routing.RegisterRoute(nameof(RegisterPage), typeof(RegisterPage));
            Routing.RegisterRoute(nameof(ListPage), typeof(ListPage));
        }
    }
}
