using PackageTracker.Models;

namespace PackageTracker.Services;

public class TrackingService
{
    // Simula uma fonte de dados
    public async Task<PackageModel?> GetByCodeAsync(string code, CancellationToken ct = default)
    {
        await Task.Delay(500, ct); // simula latência

        if (string.IsNullOrWhiteSpace(code))
            return null;

        // Alguns códigos "conhecidos"
        var known = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "BR123", "BR456", "BR789"
        };

        var rnd = new Random(code.GetHashCode());

        if (!known.Contains(code))
        {
            // Pode simular "não encontrado"
            if (code.Length < 5) return null;
        }

        var model = new PackageModel
        {
            TrackingId = code.ToUpperInvariant(),
            Status = rnd.Next(0, 3) switch
            {
                0 => "Postado",
                1 => "Em trânsito",
                _ => "Saiu para entrega"
            },
            ShippedDate = DateTime.Now.Date.AddDays(-rnd.Next(1, 7)),
            EstimatedDelivery = DateTime.Now.Date.AddDays(rnd.Next(1, 5)),
            CurrentLocation = rnd.Next(0, 3) switch
            {
                0 => "Centro de Distribuição - São Paulo/SP",
                1 => "Unidade Operacional - Curitiba/PR",
                _ => "Unidade de Entrega - Belo Horizonte/MG"
            }
        };

        // Histórico fictício
        var baseDate = model.ShippedDate;
        model.History.Add(new PackageEvent { Timestamp = baseDate.AddHours(9), Location = "Agência - Origem", Description = "Objeto postado" });
        model.History.Add(new PackageEvent { Timestamp = baseDate.AddDays(1).AddHours(2), Location = "Centro de Distribuição - Origem", Description = "Objeto encaminhado" });
        model.History.Add(new PackageEvent { Timestamp = baseDate.AddDays(2).AddHours(11), Location = "Centro de Distribuição - Intermediário", Description = "Objeto em trânsito" });
        model.History.Add(new PackageEvent { Timestamp = baseDate.AddDays(3).AddHours(8), Location = model.CurrentLocation, Description = "Objeto em processamento" });

        if (model.Status == "Saiu para entrega")
        {
            model.History.Add(new PackageEvent { Timestamp = DateTime.Now.AddHours(-1), Location = model.CurrentLocation, Description = "Saiu para entrega ao destinatário" });
        }

        return model;
    }
}
