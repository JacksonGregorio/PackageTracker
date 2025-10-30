using PackageTracker.ViewModels;
using PackageTracker.Services;

namespace PackageTracker.Pages;

[QueryProperty(nameof(TrackingCode), "code")]
public partial class ResultsPage : ContentPage
{
    private readonly ResultsViewModel _vm;
    private string _trackingCode = string.Empty;

    public string TrackingCode
    {
        get => _trackingCode;
        set
        {
            _trackingCode = value;
            _ = _vm.LoadAsync(_trackingCode);
        }
    }

    public ResultsPage()
    {
        InitializeComponent();
        _vm = new ResultsViewModel(new TrackingService());
        BindingContext = _vm;
    }
}
