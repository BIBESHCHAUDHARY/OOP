namespace OOP;

public class Laptop : ElectronicDevice
{
    // Constructor to initialize Brand and Price using base class constructor
    public Laptop(string brand, decimal price) : base(brand, price)
    {
    }

    // Method to simulate turning on the laptop battery
    public void TurnOnBattery()
    {
        Console.WriteLine($"{Brand} laptop battery is now turned on.");
    }

    // Override the ShowInfo() method to display laptop details
    public override void ShowInfo()
    {
        Console.WriteLine($"Laptop Information:");
        Console.WriteLine($"  Brand: {Brand}");
        Console.WriteLine($"  Price: ${Price:F2}");
    }
}

