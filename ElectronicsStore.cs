namespace OOP;

public class ElectronicsStore
{
    // List to maintain ElectronicDevice objects
    private List<ElectronicDevice> devices;

    // Constructor to initialize the list
    public ElectronicsStore()
    {
        devices = new List<ElectronicDevice>();
    }

    // Method to add a device to the store
    public void AddDevice(ElectronicDevice device)
    {
        if (device != null)
        {
            devices.Add(device);
            Console.WriteLine($"Device added to store: {device.Brand}");
        }
    }

    // Method to remove a device from the store
    public void RemoveDevice(ElectronicDevice device)
    {
        if (device != null && devices.Remove(device))
        {
            Console.WriteLine($"Device removed from store: {device.Brand}");
        }
        else
        {
            Console.WriteLine($"Device not found in store: {device?.Brand ?? "Unknown"}");
        }
    }

    // Method to display information of all devices in the store
    public void ShowAllDeviceDetails()
    {
        if (devices.Count == 0)
        {
            Console.WriteLine("No devices in the store.");
            return;
        }

        Console.WriteLine("\n=== All Devices in Store ===");
        for (int i = 0; i < devices.Count; i++)
        {
            Console.WriteLine($"\n--- Device {i + 1} ---");
            
            // Call ShowInfo() for each device
            devices[i].ShowInfo();
            
            // Downcast and call child-specific methods
            if (devices[i] is Laptop laptop)
            {
                laptop.TurnOnBattery();
            }
            else if (devices[i] is Smartphone smartphone)
            {
                smartphone.EnableCamera();
            }
        }
        Console.WriteLine("\n===========================\n");
    }
}

