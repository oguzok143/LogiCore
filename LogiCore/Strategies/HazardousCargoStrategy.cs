using LogiCore.Models;

namespace LogiCore.Strategies;

public class HazardousCargoStrategy : IFreightStrategy
{
    public string Name => "Опасный товар";
    public string Code => "HAZ";
    public decimal? CalculateCost(ShipmentOrder order)
    {
        if (order.Type != CargoType.Hazardous)
            return null;

        var baseStrategy = new StandardGroundStrategy();
        decimal? baseCost = baseStrategy.CalculateCost(order);
        if (baseCost == null)
            return null;
        const decimal insurance = 500m;
        decimal cost = baseCost.Value + insurance;
        cost *= 1.5m;
        return cost;
    }
}