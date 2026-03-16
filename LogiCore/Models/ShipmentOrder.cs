namespace LogiCore.Models;

public class ShipmentOrder
{
    public double Weight { get; set; }
    public double Volume { get; set; }
    public int Distance { get; set; }
    public CargoType Type { get; set; }
    public bool IsUrgent { get; set; }
    
}