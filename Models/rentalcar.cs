internal static class RentalCarDriver
{
    public static void Run()
    {
        var car1 = new RentalCar("mercedz", "3 Series", "Saloon", "251-D-1001", 20000.00, true);
        car1.Borrow();
        car1.ReturnCar();
        car1.Display();
        car1.IsBorrowed();
        car1.CheckPrice();

        var car2 = new RentalCar("BMW", "Class A", "MPV", "251-A-1001", 30000.00, true);
        car2.Borrow();
        car2.ReturnCar();
        car2.Display();
        car2.IsBorrowed(); 
        car2.CheckPrice();

        var car3 = new RentalCar("Tesla", "Tesla 1", "CrossOver", "358-D-1001", 11000.00, false);
        car3.Borrow();
        car3.ReturnCar();
        car3.Display();
        car3.IsBorrowed();
        car3.CheckPrice();

        var car4 = new RentalCar("BYD", "Astra", "HatchBack", "257-D-1008", 5000.00, false);
        car4.Borrow();
        car4.ReturnCar();
        car4.Display();
        car4.IsBorrowed();
        car4.CheckPrice();

        try
        {
            var invalidCar = new RentalCar("", "", "Saloon", "", 200.00, false);
            invalidCar.Display();
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Error creating RentalCar: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("RentalCarDriver Run method completed.");
        }
    }
}
}