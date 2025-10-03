using System;

interface IVehicle
{
    void Drive();
    void Refuel();
}

class Car : IVehicle
{
    public string Brand;public string Model;public string Fuel;
    public Car(string brand, string model, string fuel) { Brand = brand; Model = model; Fuel = fuel;}
    public void Drive() {Console.WriteLine($"Автомобиль {Brand} {Model} едет."); }
    public void Refuel() {Console.WriteLine($"Автомобиль {Brand} {Model} заправлен топливом: {Fuel}.");}
}

class Motorcycle : IVehicle
{
    public string Type; public int Engine;
    public Motorcycle(string type, int engine) {Type = type; Engine = engine;}
    public void Drive() {Console.WriteLine($"Мотоцикл {Type} с двигателем {Engine}cc едет.");}
    public void Refuel() {Console.WriteLine($"Мотоцикл {Type} заправлен.");}
}

class Truck : IVehicle
{
    public int Capacity; public int Axles;
    public Truck(int capacity, int axles) {Capacity = capacity; Axles = axles;}
    public void Drive() {Console.WriteLine($"Грузовик с грузоподъемностью {Capacity}т и {Axles} осями едет.");}
    public void Refuel() {Console.WriteLine("Грузовик заправлен.");}
}

class Bus : IVehicle
{
    public int Seats; public string Route;
    public Bus(int seats, string route) { Seats = seats; Route = route; }
    public void Drive() { Console.WriteLine($"Автобус на {Seats} мест едет по маршруту {Route}."); }
    public void Refuel() { Console.WriteLine("Автобус заправлен."); }
}

abstract class VehicleFactory
{
    public abstract IVehicle CreateVehicle();
}

class CarFactory : VehicleFactory
{
    string brand, model,fuel;
    public CarFactory(string b, string m, string f) {brand = b; model = m; fuel = f;}
    public override IVehicle CreateVehicle() {return new Car(brand, model, fuel);}
}

class MotorcycleFactory : VehicleFactory
{
    string type; int engine;
    public MotorcycleFactory(string t,int e) { type = t; engine = e; }
    public override IVehicle CreateVehicle() { return new Motorcycle(type, engine); }
}

class TruckFactory : VehicleFactory
{
    int capacity, axles;
    public TruckFactory(int c, int a) { capacity =c; axles= a; }
    public override IVehicle CreateVehicle() { return new Truck(capacity, axles); }
}

class BusFactory : VehicleFactory
{
    int seats; string route;
    public BusFactory(int s,string r) { seats=s; route=r; }
    public override IVehicle CreateVehicle() { return new Bus(seats, route); }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Выберите транспорт: 1-Автомобиль 2-Мотоцикл 3-Грузовик 4-Автобус");
        string choice =Console.ReadLine();
        VehicleFactory factory= null;
        switch (choice)
        {
            case "1":
                Console.Write("Марка: "); string brand =Console.ReadLine();
                Console.Write("Модель: "); string model =Console.ReadLine();
                Console.Write("Топливо: "); string fuel= Console.ReadLine();
                factory = new CarFactory(brand, model, fuel);
                break;
            case "2":
                Console.Write("Тип: "); string type = Console.ReadLine();
                Console.Write("Объем двигателя: "); int engine =int.Parse(Console.ReadLine());
                factory = new MotorcycleFactory(type,engine);
                break;
            case "3":
                Console.Write("Грузоподъемность (т): "); int capacity = int.Parse(Console.ReadLine());
                Console.Write("Количество осей: "); int axles = int.Parse(Console.ReadLine());
                factory = new TruckFactory(capacity, axles);
                break;
            case "4":
                Console.Write("Количество мест: "); int seats = int.Parse(Console.ReadLine());
                Console.Write("Маршрут: "); string route = Console.ReadLine();
                factory = new BusFactory(seats, route);
                break;
            default:
                Console.WriteLine("Неверный выбор."); return;
        }
        IVehicle v= factory.CreateVehicle();
        v.Drive();
        v.Refuel();
    }
}
