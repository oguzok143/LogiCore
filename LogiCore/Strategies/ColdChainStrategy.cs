using LogiCore.Models;

namespace LogiCore.Strategies;

public class ColdChainStrategy : IFreightStrategy
{
    public string Name => "Холодная цепь";
    public string Code => "COLD";

    public decimal? CalculateCost(ShipmentOrder order)
    {
        if (order.Type != CargoType.Perishable)
            return null;
        const decimal basePerKm = 3m;
        const decimal coolingPerKm = 1m;
        const decimal refrigerantChange = 800m;
        decimal cost = (decimal)order.Distance * (basePerKm + coolingPerKm);

        if (order.Distance > 1000)
            cost += refrigerantChange;
        return cost;
    }
}