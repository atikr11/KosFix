using CivicWatch.Pages;
namespace CivicWatch;
public partial class AppShell : Shell
{
    bool _navigating;

    internal async Task NavigateOnceAsync(Func<string> route)
    {
        if (_navigating) return;
        _navigating = true;
        try
        {
            await GoToAsync(route(), animate: false);
        }
        finally
        {
            _navigating = false;
        }
    }

    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute("report", typeof(ReportPage));
        Routing.RegisterRoute("confirm", typeof(ConfirmPage));
        Routing.RegisterRoute("detail", typeof(DetailPage));
    }
}
