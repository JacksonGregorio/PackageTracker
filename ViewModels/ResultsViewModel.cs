using PackageTracker.Models;
using PackageTracker.Services;

namespace PackageTracker.ViewModels;

public class ResultsViewModel : BaseViewModel
{
    private readonly TrackingService _service;
    private PackageModel? _package;
    private bool _notFound;

    public PackageModel? Package
    {
        get => _package;
        set { _package = value; OnPropertyChanged(); }
    }

    public bool NotFound
    {
        get => _notFound;
        set { _notFound = value; OnPropertyChanged(); }
    }

    public ResultsViewModel(TrackingService service)
    {
        _service = service;
    }

    public async Task LoadAsync(string code)
    {
        NotFound = false;
        Package = null;
        IsBusy = true;
        try
        {
            Package = await _service.GetByCodeAsync(code);
            NotFound = Package is null;
        }
        finally { IsBusy = false; }
    }
}
