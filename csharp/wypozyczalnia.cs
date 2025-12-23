using System;
using System.Collections.Generic;

class Car
{
    public int Id { get; }
    public string Brand { get; }
    public string Model { get; }
    public string Type { get; }      
    public double DailyPrice { get; }
    public bool IsAvailable { get; set; }

    public Car(int id, string brand, string model, string type, double dailyPrice)
    {
        Id = id;
        Brand = brand;
        Model = model;
        Type = type;
        DailyPrice = dailyPrice;
        IsAvailable = true;
    }

    public override string ToString()
    {
        string status = IsAvailable ? "DOSTEPNY" : "WYNAJETY";
        return $"[{Id}] {Brand} {Model} | {Type} | {DailyPrice} zl/dzien | {status}";
    }
}

class Customer
{
    public int Id { get; }
    public string Name { get; }

    public Customer(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public override string ToString()
    {
        return $"[{Id}] {Name}";
    }
}

class Rental
{
    public int Id { get; }
    public Car Car { get; }
    public Customer Customer { get; }
    public int Days { get; }
    public DateTime StartDate { get; }
    public DateTime? EndDate { get; private set; }
    public double TotalCost { get; }

    public Rental(int id, Car car, Customer customer, int days)
    {
        Id = id;
        Car = car;
        Customer = customer;
        Days = days;
        StartDate = DateTime.Now;
        EndDate = null;
        TotalCost = CalculateCost();
    }

    double CalculateCost()
    {
        double multiplier = 1.0;

        if (Car.Type.ToLower() == "economy") multiplier = 1.0;
        else if (Car.Type.ToLower() == "suv") multiplier = 1.2;
        else if (Car.Type.ToLower() == "premium") multiplier = 1.5;

        return Days * Car.DailyPrice * multiplier;
    }

    public bool IsActive()
    {
        return EndDate == null;
    }

    public void Close()
    {
        EndDate = DateTime.Now;
    }

    public override string ToString()
    {
        if (IsActive())
            return $"[{Id}] {Car.Brand} {Car.Model} -> {Customer.Name} | dni: {Days} | koszt: {TotalCost:0.00} zl | AKTYWNY";
        return $"[{Id}] {Car.Brand} {Car.Model} -> {Customer.Name} | dni: {Days} | koszt: {TotalCost:0.00} zl | ZAKONCZONY";
    }
}

class Program
{
    static void Main()
    {
        List<Car> cars = new List<Car>()
        {
            new Car(1, "Toyota", "Yaris", "Economy", 120),
            new Car(2, "Skoda", "Octavia", "Economy", 150),
            new Car(3, "Nissan", "Qashqai", "SUV", 220),
            new Car(4, "BMW", "5", "Premium", 400),
        };

        List<Customer> customers = new List<Customer>()
        {
            new Customer(1, "Jan Kowalski"),
            new Customer(2, "Anna Nowak"),
        };

        List<Rental> rentals = new List<Rental>();

        int nextCustomerId = 3;
        int nextRentalId = 1;

        while (true)
        {
            Console.WriteLine("\n=== WYPOZYCZALNIA SAMOCHODOW (C#) ===");
            Console.WriteLine("1 - Lista samochodow");
            Console.WriteLine("2 - Lista dostepnych samochodow");
            Console.WriteLine("3 - Lista klientow");
            Console.WriteLine("4 - Dodaj klienta");
            Console.WriteLine("5 - Wynajmij samochod (rezerwacja)");
            Console.WriteLine("6 - Zwroc samochod");
            Console.WriteLine("7 - Aktywne wynajmy");
            Console.WriteLine("8 - Historia wynajmow");
            Console.WriteLine("0 - Wyjscie");
            Console.Write("Wybor: ");

            string wybor = (Console.ReadLine() ?? "").Trim();

            switch (wybor)
            {
                case "1":
                    ListCars(cars, onlyAvailable: false);
                    Pause();
                    break;
                case "2":
                    ListCars(cars, onlyAvailable: true);
                    Pause();
                    break;
                case "3":
                    ListCustomers(customers);
                    Pause();
                    break;
                case "4":
                    nextCustomerId = AddCustomer(customers, nextCustomerId);
                    Pause();
                    break;
                case "5":
                    nextRentalId = RentCar(cars, customers, rentals, nextRentalId);
                    Pause();
                    break;
                case "6":
                    ReturnCar(rentals);
                    Pause();
                    break;
                case "7":
                    ListRentals(rentals, onlyActive: true);
                    Pause();
                    break;
                case "8":
                    ListRentals(rentals, onlyActive: false);
                    Pause();
                    break;
                case "0":
                    Console.WriteLine("Koniec.");
                    return;
                default:
                    Console.WriteLine("Nie ma takiej opcji.");
                    break;
            }
        }
    }

    static void Pause()
    {
        Console.WriteLine("Enter aby kontynuowac...");
        Console.ReadLine();
    }

    static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string s = (Console.ReadLine() ?? "").Trim();

            if (int.TryParse(s, out int value))
                return value;

            Console.WriteLine("Blad: wpisz liczbe calkowita.");
        }
    }

    static int ReadPositiveInt(string prompt)
    {
        while (true)
        {
            int x = ReadInt(prompt);
            if (x > 0) return x;
            Console.WriteLine("Blad: liczba musi byc > 0.");
        }
    }

    static Car? FindCar(List<Car> cars, int id)
    {
        foreach (var c in cars)
            if (c.Id == id) return c;
        return null;
    }

    static Customer? FindCustomer(List<Customer> customers, int id)
    {
        foreach (var c in customers)
            if (c.Id == id) return c;
        return null;
    }

    static Rental? FindRental(List<Rental> rentals, int id)
    {
        foreach (var r in rentals)
            if (r.Id == id) return r;
        return null;
    }

    static void ListCars(List<Car> cars, bool onlyAvailable)
    {
        Console.WriteLine("\n--- Samochody ---");
        foreach (var c in cars)
        {
            if (onlyAvailable && !c.IsAvailable) continue;
            Console.WriteLine(c);
        }
    }

    static void ListCustomers(List<Customer> customers)
    {
        Console.WriteLine("\n--- Klienci ---");
        foreach (var c in customers)
            Console.WriteLine(c);
    }

    static void ListRentals(List<Rental> rentals, bool onlyActive)
    {
        Console.WriteLine("\n--- Wynajmy ---");
        foreach (var r in rentals)
        {
            if (onlyActive && !r.IsActive()) continue;
            Console.WriteLine(r);
        }
    }

    static int AddCustomer(List<Customer> customers, int nextId)
    {
        Console.Write("Imie i nazwisko klienta: ");
        string name = (Console.ReadLine() ?? "").Trim();

        if (name == "")
        {
            Console.WriteLine("Blad: nazwa nie moze byc pusta.");
            return nextId;
        }

        customers.Add(new Customer(nextId, name));
        Console.WriteLine("Dodano klienta.");
        return nextId + 1;
    }

    static int RentCar(List<Car> cars, List<Customer> customers, List<Rental> rentals, int nextRentalId)
    {
        Console.WriteLine("\nWynajem samochodu");
        ListCars(cars, onlyAvailable: true);

        int carId = ReadInt("Podaj ID samochodu: ");
        Car? car = FindCar(cars, carId);

        if (car == null)
        {
            Console.WriteLine("Nie ma takiego samochodu.");
            return nextRentalId;
        }

        if (!car.IsAvailable)
        {
            Console.WriteLine("Ten samochod jest juz wynajety.");
            return nextRentalId;
        }

        ListCustomers(customers);
        int customerId = ReadInt("Podaj ID klienta: ");
        Customer? customer = FindCustomer(customers, customerId);

        if (customer == null)
        {
            Console.WriteLine("Nie ma takiego klienta.");
            return nextRentalId;
        }

        int days = ReadPositiveInt("Na ile dni? ");
        Rental rental = new Rental(nextRentalId, car, customer, days);
        rentals.Add(rental);
        car.IsAvailable = false;

        Console.WriteLine($"Wynajem utworzony. Koszt: {rental.TotalCost:0.00} zl");
        return nextRentalId + 1;
    }

    static void ReturnCar(List<Rental> rentals)
    {
        Console.WriteLine("\nZwrot samochodu");
        ListRentals(rentals, onlyActive: true);

        int rentalId = ReadInt("Podaj ID wynajmu do zakonczenia: ");
        Rental? rental = FindRental(rentals, rentalId);

        if (rental == null)
        {
            Console.WriteLine("Nie ma takiego wynajmu.");
            return;
        }

        if (!rental.IsActive())
        {
            Console.WriteLine("Ten wynajem jest juz zakonczony.");
            return;
        }

        rental.Close();
        rental.Car.IsAvailable = true;
        Console.WriteLine("Zwrot przyjety. Wynajem zakonczony.");
    }
}