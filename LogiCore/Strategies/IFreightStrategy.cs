using LogiCore.Models;

namespace LogiCore.Strategies;

public interface IFreightStrategy
{
    string Name { get; }
    string Code { get; }
    decimal? CalculateCost(ShipmentOrder order);
}