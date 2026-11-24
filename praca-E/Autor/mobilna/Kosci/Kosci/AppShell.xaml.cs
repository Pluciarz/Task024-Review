namespace Kosci
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            Routing.RegisterRoute("WynikPage", typeof(WynikPage));
            InitializeComponent();
        }
    }
}
