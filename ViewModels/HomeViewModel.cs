using PackageTracker.Utils;

namespace PackageTracker.ViewModels;

public class HomeViewModel : BaseViewModel
{
    private string _trackingCode = string.Empty;
    public string TrackingCode
    {
        get => _trackingCode;
        set { _trackingCode = value; OnPropertyChanged(); _searchCommand?.RaiseCanExecuteChanged(); }
    }

    private RelayCommand? _searchCommand;
    public RelayCommand SearchCommand => _searchCommand ??= new RelayCommand(async () =>
    {
        if (IsBusy) return;
        IsBusy = true;
        try
        {
            await Shell.Current.GoToAsync(nameof(PackageTracker.Pages.ResultsPage), new Dictionary<string, object>
            {
                { "code", TrackingCode }
            });
        }
        finally { IsBusy = false; }
    }, () => !string.IsNullOrWhiteSpace(TrackingCode));
}
