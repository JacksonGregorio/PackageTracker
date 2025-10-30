using PackageTracker.Pages;

namespace PackageTracker;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(ResultsPage), typeof(ResultsPage));
    }
}
