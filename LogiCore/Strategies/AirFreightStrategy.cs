using LogiCore.Models;

namespace LogiCore.Strategies;

public class AirFreightStrategy : IFreightStrategy
{
    public string Name => "Экспресс (авиа)";
    public string Code => "AIR";

    public decimal? CalculateCost(ShipmentOrder order)
    {
        const decimal basePerKm = 6m;
        double volumetricWeight = order.Volume * 167;
        double chargeableWeight = Math.Max(order.Weight, volumetricWeight);
        decimal cost = (decimal)order.Distance * basePerKm + (decimal)chargeableWeight * 0.1m;
        return cost;
    }
}