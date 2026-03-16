using LogiCore.Models;
using LogiCore.Strategies;

namespace LogiCore.Services;

public class FreightCalculator
{
    private IFreightStrategy _strategy;

    public FreightCalculator(IFreightStrategy strategy)
    {
        _strategy = strategy;
    }

    public void SetStrategy(IFreightStrategy strategy)
    {
        _strategy = strategy;
    }

    public decimal? GetTotalCost(ShipmentOrder order)
    {
        return _strategy.CalculateCost(order);
    }

    public void CompareStrategies(ShipmentOrder order, List<IFreightStrategy> strategies)
    {
        Console.WriteLine("Сравнение тарифов");
        foreach (var strategy in strategies)
        {
            var cost = strategy.CalculateCost(order);
            if (cost == null)
                Console.WriteLine($"{strategy.Name}: Недоступно для этого типа груза");
            else
            {
                Console.WriteLine($"{strategy.Name}: {cost.Value:F2} RUB");
            }
        }
    }
}