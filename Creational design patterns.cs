using System;

abstract class Car
{
    public Double Weight { get; set; }
    public Double Length { get; set; }
    public Double MaxSpeed { get; set; }

    protected Car(Double weight, Double length, Double maxSpeed)
    {
        Weight = weight;
        Length = length;
        MaxSpeed = maxSpeed;
    }

    public abstract Car Clone();

    public override string ToString() => $"Weight={Weight}, Length={Length}, MaxSpeed={MaxSpeed}";
}

class Vehicle : Car
{

    public string WheelDrive { get; set; }
    public string Color { get; set; }
    public string ClassType { get; set; }

    public Vehicle(Double weight, Double length, Double maxSpeed, string wheelDrive, String color, string classType)
    : base(weight, length, maxSpeed)
    {
        WheelDrive = wheelDrive;
        Color = color;
        ClassType = classType;
    }

    public override Car Clone()
    {
        return (Car)this.MemberwiseClone();
    }

    public override string ToString()
    {
        return base.ToString() + $", WheelDrive={WheelDrive}, Color={Color}, ClassType={ClassType}";

    }
}

 
class Cargo : Car
{
    public override Car Clone()
    {
        return (Car)this.MemberwiseClone();
    }

    public Double Tonnage { get; set; }
    public Double TankVolume { get; set; }
    public int AxlesCount { get; set; }

    public Cargo(Double weight, Double length, Double maxSpeed, Double tonnage, Double tankVolume, int axlesCount)
        : base(weight, length, maxSpeed)
    {
        Tonnage = tonnage;
        TankVolume = tankVolume;
        AxlesCount = axlesCount;
    }

    public override string ToString()
    {
        return base.ToString() + $", Tonnage={Tonnage}, TankVolume={TankVolume}, AxlesCount={AxlesCount}";
    }

}

class Tank : Car
{
    public override Car Clone()
    {
        return (Car)this.MemberwiseClone();
    }



    public int Projectilecaliber { get; set; }
    public int ShotsPerMinute { get; set; } 
    public int CrewSize { get; set; }

    public Tank(Double weight, Double length, Double maxSpeed, int projectilecaliber, int shotsPerMinute, int crewSize)
        : base(weight, length, maxSpeed)
    {
        Projectilecaliber = projectilecaliber;
        ShotsPerMinute = shotsPerMinute;
        CrewSize = crewSize;
    }
    

        public override string ToString()
    {
        return base.ToString() + $", Projectilecaliber={Projectilecaliber}, ShotsPerMinute={ShotsPerMinute}, CrewSize={CrewSize}";
    }
}


interface IcarFactory
{
    Vehicle CreateVehicle();
    Cargo CreateCargo();
    Tank CreateTank();

}

class Audi : Vehicle
{
    public Audi() : base(1600, 3.0, 240, "front", "black", "sedan") { }
    
    }
class Honda : Vehicle
{
    public Honda() : base(1500, 2.8, 220, "front", "white", "hatchback") { }
}

class Tesla : Vehicle
{
    public Tesla() : base(2000, 4.5, 250, "all", "red", "sedan") { }
}

class Volvo : Cargo
{
    public Volvo() : base(8000, 7.0, 180, 20, 300, 4) { }
}

class Scania : Cargo
{
    public Scania() : base(9000, 8.0, 170, 25, 400, 6) { }
}

class Man : Cargo
{
    public Man() : base(8500, 7.5, 175, 22, 350, 4) { }
}

class Abrams : Tank
{
    public Abrams() : base(60000, 8.0, 70, 120, 10, 4) { }
}

class Merkava : Tank
{
    public Merkava() : base(65000, 9.0, 65, 105, 12, 5) { }
}

class Tiger : Tank
{
    public Tiger() : base(55000, 7.5, 60, 88, 15, 3) { }
}


interface ICarFactory
{
    Vehicle CreateVehicle();
    Cargo CreateCargo();
    Tank CreateTank();
}

class EuropeFactory : ICarFactory
{
    public Vehicle CreateVehicle() => new Audi();
    public Cargo CreateCargo() => new Volvo();
    public Tank CreateTank() => new Tiger();
}

class AmericaFactory : ICarFactory
{
    public Vehicle CreateVehicle() => new Tesla();
    public Cargo CreateCargo() => new Man();
    public Tank CreateTank() => new Abrams();
}

class IsraelFactory : ICarFactory
{
    public Vehicle CreateVehicle() => new Honda();
    public Cargo CreateCargo() => new Scania();
    public Tank CreateTank() => new Merkava();
}

class CarManager
{
    private static CarManager _instance;
    private List<Car> _cars = new List<Car>();
    private CarManager() { }

    public static CarManager Instance => _instance ??= new CarManager();

    public void AddCar(Car car) => _cars.Add(car);
    public void ShowAllCars()
    {
        Console.WriteLine("=== List of machines ===");
        for (int i = 0; i < _cars.Count; i++)
            Console.WriteLine($"[{i}] {_cars[i]}");
    }
    public void RemoveCar(int index)
    {
        if (index >= 0 && index < _cars.Count)
            _cars.RemoveAt(index);
    }
}


class Program
{
    static void Main()
    {
        CarManager manager = CarManager.Instance;
        bool running = true;

        while (running)
        {
            Console.WriteLine("1 - Create a new object");
            Console.WriteLine("2 - Show all cars");
            Console.WriteLine("3 - Delete object");
            Console.WriteLine("0 - Exit");
            Console.Write("Your choice: ");
            string input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    Console.WriteLine("Choose a region: 1 - Europe, 2 - America, 3 - Israel");
                    string region = Console.ReadLine();
                    ICarFactory factory = region switch
                    {
                        "1" => new EuropeFactory(),
                        "2" => new AmericaFactory(),
                        "3" => new IsraelFactory(),
                        _ => new EuropeFactory()
                    };

                    Console.WriteLine("Choose a type: 1 - Vehicle, 2 - Cargo, 3 - Tank");
                    string type = Console.ReadLine();

                    Car car = type switch
                    {
                        "1" => factory.CreateVehicle(),
                        "2" => factory.CreateCargo(),
                        "3" => factory.CreateTank(),
                        _ => null
                    };

                    if (car != null)
                        manager.AddCar(car);
                    else
                        Console.WriteLine("Wrong choice!");
                    break;

                case "2":
                    manager.ShowAllCars();
                    break;

                case "3":
                    manager.ShowAllCars();
                    Console.Write("Enter the object number: ");
                    int index = int.Parse(Console.ReadLine());
                    manager.RemoveCar(index);
                    break;

                case "0":
                    running = false;
                    break;
            }
        }
    }
}

