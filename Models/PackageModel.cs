using System.Collections.ObjectModel;

namespace PackageTracker.Models;

public class PackageModel
{
    public string TrackingId { get; set; } = string.Empty;
    public string Status { get; set; } = "Em processamento";
    public DateTime ShippedDate { get; set; }
    public DateTime EstimatedDelivery { get; set; }
    public string CurrentLocation { get; set; } = "—";
    public ObservableCollection<PackageEvent> History { get; set; } = new();
}
