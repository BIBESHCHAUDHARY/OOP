namespace OOP;

public class Smartphone : ElectronicDevice
{
    // Constructor to initialize Brand and Price using base class constructor
    public Smartphone(string brand, decimal price) : base(brand, price)
    {
    }

    // Method to simulate enabling the smartphone camera
    public void EnableCamera()
    {
        Console.WriteLine($"{Brand} smartphone camera is now enabled.");
    }

    // Override the ShowInfo() method to display smartphone details
    public override void ShowInfo()
    {
        Console.WriteLine($"Smartphone Information:");
        Console.WriteLine($"  Brand: {Brand}");
        Console.WriteLine($"  Price: ${Price:F2}");
    }
}

