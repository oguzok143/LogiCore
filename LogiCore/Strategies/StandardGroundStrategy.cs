using LogiCore.Models;

namespace LogiCore.Strategies;

public class StandardGroundStrategy : IFreightStrategy
{
    public string Name => "Стандарт (наземный)";
    public string Code => "STD";

    public decimal? CalculateCost(ShipmentOrder order)
    {
        const decimal basePerKm = 2m;
        const decimal weightCoeff = 0.05m;
        decimal cost = (decimal)order.Distance * basePerKm + (decimal)order.Weight * weightCoeff;
        if (order.Weight > 100)
            cost *= 0.95m;
        return cost;
    }
}