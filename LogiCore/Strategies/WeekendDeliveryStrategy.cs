using LogiCore.Models;

namespace LogiCore.Strategies;

public class WeekendDeliveryStrategy : IFreightStrategy
{
    public string Name => "Доставка в выходные";
    public string Code => "WEEKEND";
    
    private readonly IFreightStrategy _inner = new StandardGroundStrategy();

    public decimal? CalculateCost(ShipmentOrder order)
    {
        var baseCost = _inner.CalculateCost(order);
        if (baseCost == null)
            return null;
        return baseCost.Value * 1.2m;
    }
}