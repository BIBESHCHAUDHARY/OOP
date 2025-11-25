using OOP;

// Create an ElectronicsStore object
ElectronicsStore store = new ElectronicsStore();

// Create Laptop and Smartphone objects with brand and price
Laptop laptop1 = new Laptop("Dell", 1299.99m);
Laptop laptop2 = new Laptop("HP", 899.99m);
Smartphone smartphone1 = new Smartphone("Samsung", 799.99m);
Smartphone smartphone2 = new Smartphone("Apple", 1099.99m);

// Add them to the store
Console.WriteLine("Adding devices to store...\n");
store.AddDevice(laptop1);
store.AddDevice(laptop2);
store.AddDevice(smartphone1);
store.AddDevice(smartphone2);

// Call ShowAllDeviceDetails() to display info and child-specific behavior
store.ShowAllDeviceDetails();
