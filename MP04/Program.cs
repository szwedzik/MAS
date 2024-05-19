using System;
using System.Reflection;

// Attribute
using S_CAR = MP04.Attribute.SCar;
using D_CAR = MP04.Attribute.DCar;
// Unique
using Car = MP04.Unique.Car;
// Subset
using Employee = MP04.Subset.Employee;
using Rental = MP04.Subset.Rental;
// Ordered
using O_Employee = MP04.Ordered.Employee;
using RentalAgency = MP04.Ordered.RentalAgency;
using Reservation = MP04.Ordered.Reservation;
// Bag
using B_Car = MP04.Bag.Car;
using B_Employee = MP04.Bag.Employee;
using B_Rental = MP04.Bag.RentalAgency;
using B_Reservation = MP04.Bag.Reservation;
// Xor 
using Retro = MP04.Xor.Retro;
using Modern = MP04.Xor.Modern;
using XCar = MP04.Xor.Car;

namespace MP04;

class Program
{
    static void Main(string[] args)
    {
        Attributes();
        Unique();
        Subset();
        Ordered();
        Bag();
        Xor();
    }

    static void Xor()
    {
        Retro retro = new Retro();
        Modern modern = new Modern();
        
        XCar car1 = new XCar("5UXWX9C55DLK59863", "BMW", "M4", 1999`);
        XCar car2 = new XCar("WBANX91089CU47561", "BMW", "M1", 2023);
        car1.AssignClass(retro, modern);
        car2.AssignClass(retro, modern);
        
        Console.WriteLine("\nRetro:");
        retro.ShowCars();
        
        Console.WriteLine("\nModern:");
        modern.ShowCars();
        
    }
    static void Bag()
    {
        Console.WriteLine("\nBag:");
        B_Rental rental = new B_Rental("MotorSport Rental");
        
        B_Car car1 = new B_Car("5UXWX9C55DLK59863", "BMW", "M4", 2023);
        B_Car car2 = new B_Car("WBANX91089CU47561", "BMW", "M1", 2023);
        
        B_Employee emp1 = new B_Employee(1, "John", "Doe");
        B_Employee emp2 = new B_Employee(2, "Jane", "Doe");
        
        rental.AddEmployee(emp1);
        rental.AddEmployee(emp2);
        rental.AddCar(car1);
        rental.AddCar(car2);
        
        B_Reservation res1 = new B_Reservation(1, new DateTime(2021, 6, 1), rental, car1, emp1);
        B_Reservation res2 = new B_Reservation(2, new DateTime(2024, 7, 2), rental, car2, emp2);
        
        Console.WriteLine(rental);
        Console.WriteLine(res1);
        Console.WriteLine(res2);
    }
    static void Ordered()
    {
        Console.WriteLine("\nOrdered:");
        
        RentalAgency agency = new RentalAgency("SuperCars");
        
        O_Employee emp1 = new O_Employee(1, "John", "Doe");
        O_Employee emp2 = new O_Employee(2, "Jane", "Doe");
        O_Employee emp3 = new O_Employee(3, "Alice", "Smith");
        
        agency.AddEmployee(emp1);
        agency.AddEmployee(emp2);
        agency.AddEmployee(emp3);
        
        agency.Manager = emp1;
        
        Reservation res1 = new Reservation(1, new DateTime(2021, 6, 1), emp1);
        Reservation res2 = new Reservation(2, new DateTime(2024, 7, 2), emp2);
        Reservation res3 = new Reservation(3, new DateTime(2010, 1, 3), emp3);
        
        agency.AddReservation(res1);
        agency.AddReservation(res2);
        agency.AddReservation(res3);
        
        Console.WriteLine(agency);
        
        foreach (var reservation in agency.Reservations)
        {
            Console.WriteLine(reservation);
        }
        
    }
    static void Subset()
    {
        Console.WriteLine("\nSubset:");
        
        Rental rental = new Rental("MotorSport Rental");
        
        Employee emp1 = new Employee(1, "John", "Doe");
        Employee emp2 = new Employee(2, "Jane", "Doe");
        Employee emp3 = new Employee(3, "Alice", "Smith");
        
        rental.AddEmployee(emp1);
        rental.AddEmployee(emp2);
        rental.AddEmployee(emp3);
        
        rental.Manager = emp1;
        
        Console.WriteLine(rental);

        try
        {
            Employee emp4 = new Employee(4, "Bob", "Smith");
            rental.Manager = emp4;
        } 
        catch (ArgumentException e)
        {
            Console.WriteLine($"{e.Message}");
        }
        
    }
    static void Unique()
    {
        Console.WriteLine("\nUnique:");
        try
        {
            Car car1 = new Car("1HGCM82633A004352", "Honda", "Accord", 2023);
            Car car2 = new Car("1HGCM82633A004352", "Honda", "Accord", 2023);
        }
        catch (ArgumentException e)
        {
            Console.WriteLine($"Error: {e.Message}");
        }
        
    }
    
    static void Attributes()
    {
        Console.WriteLine("Attributes:");
        try
        {
            S_CAR scar = new S_CAR("1HGCM82633A004352", "Honda", "Accord", 2023);
            SetPropertyValue(scar, "VIN", "12345678901234567");
        }
        catch (ArgumentException e)
        {
            Console.WriteLine(e.Message);
        }

        D_CAR dcar = new D_CAR("1HGCM82633A004352", "Honda", "Accord", 2023);

        SetPropertyValue(dcar, "VIN", "12345678901234567");
        SetPropertyValue(dcar, "VIN", "INVALIDVIN");
        
        static void SetPropertyValue(object obj, string propertyName, object value)
        {
            Type type = obj.GetType();
            PropertyInfo? property = type.GetProperty(propertyName, BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);

            if (property != null)
            {
                string originalValue = property.GetValue(obj)?.ToString() ?? "null";

                if (propertyName == "VIN" && value is string vin && vin.Length == 17)
                {
                    property.SetValue(obj, value);
                    Console.WriteLine($"Property {propertyName} set to {value} for object {obj}");
                }
                else
                {
                    Console.WriteLine($"Invalid value for {propertyName}");
                }
            }
            else
            {
                Console.WriteLine($"Property {propertyName} not found for object {obj}");
            }
        }
    }
}