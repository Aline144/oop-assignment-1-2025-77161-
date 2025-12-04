public interface IRentableCar
    {
        bool Borrow();
        void ReturnCar();
        void Display();
        bool IsBorrowed();
        double CheckPrice();
        void ChangePrice(double newPrice);
    }
    public abstract class RentalCarBase
    {
        public string Manufacturer { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public double Price { get; set; } = 0.0;
        public bool Borrowed { get; protected set; } = false;
        protected RentalCarBase(string manufacturer, string model, double price)
        {
            if (string.IsNullOrWhiteSpace(manufacturer) || string.IsNullOrWhiteSpace(model) || price <= 0)
            {
                Console.WriteLine("Invalid parameters provided.");
                throw new ArgumentException("Manufacturer and Model cannot be empty, and Price must be greater than zero.");
            }

            Manufacturer = manufacturer;
            Model = model;
            Price = price;
        }

        public abstract void Display();
    }
    public class RentalCar : RentalCarBase, IRentableCar
    {
        public string BodyType { get; set; } = string.Empty;
        public string RegistrationNumber { get; set; } = string.Empty;
        public RentalCar(string manufacturer, string model, string bodyType, string registrationNumber, double price, bool borrowed): base(manufacturer, model, price)
        {
            if (string.IsNullOrWhiteSpace(bodyType) || string.IsNullOrWhiteSpace(registrationNumber))
            {
                Console.WriteLine("Invalid parameters provided.");
                throw new ArgumentException("BodyType and RegistrationNumber cannot be empty");
            }

            BodyType = bodyType;
            RegistrationNumber = registrationNumber;
            Borrowed = borrowed;
        }
        public RentalCar(string manufacturer,string model,string bodyType,double price): this(manufacturer,model,bodyType,Guid.NewGuid().ToString(),price,false)
        {
        }
        public RentalCar(string manufacturer, string model, string bodyType) : this(manufacturer, model, bodyType, Guid.NewGuid().ToString(), 0.0, false)
        {
        }

        public override void Display()
        {
            Console.WriteLine(new string('*', 40));
            Console.WriteLine($"Manufacturer: {Manufacturer}, Model: {Model}, Body Type: {BodyType}, " + $"Registration: {RegistrationNumber}, Price: {Price}, Borrowed: {Borrowed}");
            Console.WriteLine(new string('*', 40));
        }
        public bool Borrow()
        {
            if (!Borrowed)
            {
                Borrowed = true;
                Console.WriteLine($"RentalCar {Manufacturer} {Model} has been borrowed.");
                return true;
            }
            else
            {
                Console.WriteLine($"RentalCar {Manufacturer} {Model} is already borrowed.");
                return false;
            }
        }
        public void ReturnCar()
        {
            if (Borrowed)
            {
                Borrowed = false;
                Console.WriteLine($"RentalCar {Manufacturer} {Model} has been returned.");
            }
            else
            {
                Console.WriteLine($"RentalCar {Manufacturer} {Model} is not borrowed.");
            }
        }
        public bool IsBorrowed() => Borrowed;

        public double CheckPrice() => Price;
        public void ChangePrice(double newPrice)
        {
            if (newPrice > 0)
            {
                Price = newPrice;
                Console.WriteLine($"RentalCar {Manufacturer} {Model} price changed to {Price}.");
            }
            else
            {
                Console.WriteLine("Invalid price. Price must be greater than zero.");
            }
        }
    }
}
}