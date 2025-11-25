namespace OOP;

public abstract class ElectronicDevice
{
    private string brand;
    private decimal price;

    // Public properties for encapsulation
    public string Brand
    {
        get { return brand; }
        set { brand = value; }
    }

    public decimal Price
    {
        get { return price; }
        set { price = value; }
    }

    // Constructor to initialize Brand and Price
    public ElectronicDevice(string brand, decimal price)
    {
        this.brand = brand;
        this.price = price;
    }

    // Abstract method to display device information
    public abstract void ShowInfo();
}

