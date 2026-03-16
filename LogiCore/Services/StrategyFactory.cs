using LogiCore.Strategies;

namespace LogiCore.Services;

public static class StrategyFactory
{
    public static IFreightStrategy GetStrategy(string tariffCode)
    {
        if (tariffCode ==  null)
            return  null;
        switch (tariffCode.Trim().ToUpperInvariant())
        {
            case "1":
                case "STD":
                    return new StandardGroundStrategy();
            case "2":
                case "AIR":
                    return new AirFreightStrategy();
            case "3":
                case "HAZ":
                    return new HazardousCargoStrategy();
            case "4":
                case "COLD":
                    return new ColdChainStrategy();
            case "5":
                case "WEEKEND":
                    return new WeekendDeliveryStrategy();
            default:
                return null;
        }
    }

    public static List<IFreightStrategy> GetAllStrategies()
    {
        return new List<IFreightStrategy>
        {
            new StandardGroundStrategy(),
            new AirFreightStrategy(),
            new HazardousCargoStrategy(),
            new ColdChainStrategy(),
            new WeekendDeliveryStrategy()
        };
    }
}