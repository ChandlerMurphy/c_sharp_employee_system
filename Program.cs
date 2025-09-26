using System;
using System.Collections.Generic;

class Program
{
    // This creates a list of the employee records that can be altered, added, and deleted throughout the program.
    static List<Employee> employees = new List<Employee>();

    static void Main()
    {
        bool running = true;

        Console.WriteLine("\nWelcome to the Employee Management system!");

        // This loop will run the menu and subsequent options in the program.
        while (running)
        {
            Console.WriteLine("\n1. Add Employee");
            Console.WriteLine("2. Display All Employees");
            Console.WriteLine("3. Search Employee");
            Console.WriteLine("4. Update Employee");
            Console.WriteLine("5. Delete Employee");
            Console.WriteLine("6. Save Employees to File");
            Console.WriteLine("7. Load Employees from File");
            Console.WriteLine("8. Exit");
            Console.Write("Choose an option (1-8): ");
            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddEmployee();
                    break;
                case "2":
                    DisplayEmployees();
                    break;
                case "3":
                    SearchEmployee();
                    break;
                case "4":
                    UpdateEmployee();
                    break;
                case "5":
                    DeleteEmployee();
                    break;
                case "6":
                    SaveEmployeesToFile();
                    break;
                case "7":
                    LoadEmployeesFromFile();
                    break;
                case "8":
                    running = false;
                    break;
                default:
                    Console.WriteLine("\nInvalid choice. Try again.");
                    break;
            }
        }
    }

    // Function handles how to add an employee to the employee list initialized above.
    static void AddEmployee()
    {
        Console.WriteLine("\nEnter a new employee:");

        Console.Write("Enter ID: ");
        string? idInput = Console.ReadLine();
        if (!int.TryParse(idInput, out int id))
        {
            Console.WriteLine("Invalid ID. Must be a number.");
            return;
        }

        Console.Write("Enter Name: ");
        string? name = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Name cannot be empty.");
            return;
        }

        Console.Write("Enter Street Address: ");
        string? street = Console.ReadLine();

        Console.Write("Enter City: ");
        string? city = Console.ReadLine();

        Console.Write("Enter Zip Code: ");
        string? zip = Console.ReadLine();

        Address address = new Address
        {
            Street = street ?? "",
            City = city ?? "",
            ZipCode = zip ?? ""
        };

        Console.Write("Is the employee full-time? (y/n): ");
        string? isFullTime = Console.ReadLine();

        if (isFullTime?.ToLower() == "y")
        {
            Console.Write("Enter monthly salary: ");
            string? salaryInput = Console.ReadLine();
            if (!decimal.TryParse(salaryInput, out decimal monthlySalary))
            {
                Console.WriteLine("Invalid salary. Must be a number.");
                return;
            }

            FullTimeEmployee fte = new FullTimeEmployee
            {
                ID = id,
                Name = name,
                Address = address,
                MonthlySalary = monthlySalary
            };

            employees.Add(fte);
        }
        else if (isFullTime?.ToLower() == "n")
        {
            Console.Write("Enter hourly rate: ");
            string? rateInput = Console.ReadLine();
            if (!decimal.TryParse(rateInput, out decimal hourlyRate))
            {
                Console.WriteLine("Invalid hourly rate. Must be a number.");
                return;
            }

            Console.Write("Enter hours worked: ");
            string? hoursInput = Console.ReadLine();
            if (!int.TryParse(hoursInput, out int hoursWorked))
            {
                Console.WriteLine("Invalid hours. Must be a whole number.");
                return;
            }

            PartTimeEmployee pte = new PartTimeEmployee
            {
                ID = id,
                Name = name,
                Address = address,
                HourlyRate = hourlyRate,
                HoursWorked = hoursWorked
            };

            employees.Add(pte);
        }
        else
        {
            Console.WriteLine("Invalid input for employment type.");
            return;
        }

        Console.WriteLine("Employee added successfully!");
    }

    // Function displays all the employees currently in our session's employee list. 
    static void DisplayEmployees()
    {
        if (employees.Count == 0)
        {
            Console.WriteLine("No employees to display.");
            return;
        }

        Console.WriteLine("\n--- Employee List ---");

        foreach (var emp in employees)
        {
            Console.WriteLine(emp);
        }
    }

    // Function searches all employees currently in our session's employee list.
    static void SearchEmployee()
    {
        Console.Write("\nEnter employee ID to search: ");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
            var emp = employees.Find(e => e.ID == id);
            if (emp != null)
            {
                Console.WriteLine("\nEmployee found:");
                Console.WriteLine(emp);
            }
            else
            {
                Console.WriteLine("\nEmployee not found.");
            }
        }
        else
        {
            Console.WriteLine("\nInvalid ID entered.");
        }
    }

    // Function updates a specified employee from our session's list of employees.
    static void UpdateEmployee()
    {
        Console.Write("\nEnter employee ID to update: ");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
            var index = employees.FindIndex(e => e.ID == id);
            if (index != -1)
            {
                Employee emp = employees[index];
                Console.WriteLine("Current employee info:");
                Console.WriteLine(emp);

                Console.Write("\nEnter new name (leave blank to keep current): ");
                string? newName = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(newName))
                    emp.Name = newName;

                Address address = emp.Address;

                Console.Write("Enter new street address (leave blank to keep current): ");
                string? newStreet = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(newStreet))
                    address.Street = newStreet;

                Console.Write("Enter new city (leave blank to keep current): ");
                string? newCity = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(newCity))
                    address.City = newCity;

                Console.Write("Enter new zip code (leave blank to keep current): ");
                string? newZip = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(newZip))
                    address.ZipCode = newZip;

                emp.Address = address;

                if (emp is FullTimeEmployee fullEmp)
                {
                    Console.Write("Enter new monthly salary (leave blank to keep current): ");
                    string? newSalaryStr = Console.ReadLine();
                    if (decimal.TryParse(newSalaryStr, out decimal newSalary))
                        fullEmp.MonthlySalary = newSalary;
                }
                else if (emp is PartTimeEmployee partEmp)
                {
                    Console.Write("Enter new hourly rate (leave blank to keep current): ");
                    string? newRateStr = Console.ReadLine();
                    if (decimal.TryParse(newRateStr, out decimal newRate))
                        partEmp.HourlyRate = newRate;

                    Console.Write("Enter new hours worked (leave blank to keep current): ");
                    string? newHoursStr = Console.ReadLine();
                    if (int.TryParse(newHoursStr, out int newHours))
                        partEmp.HoursWorked = newHours;
                }

                Console.WriteLine("Employee updated successfully.");
            }
            else
            {
                Console.WriteLine("Employee not found.");
            }
        }
        else
        {
            Console.WriteLine("Invalid ID entered.");
        }
    }

    // Function deletes an employee from the current session's employee list.
    static void DeleteEmployee()
    {
        Console.Write("\nEnter employee ID to delete: ");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
            var emp = employees.Find(e => e.ID == id);
            if (emp != null)
            {
                employees.Remove(emp);
                Console.WriteLine("Employee deleted.");
            }
            else
            {
                Console.WriteLine("Employee not found.");
            }
        }
        else
        {
            Console.WriteLine("Invalid ID entered.");
        }
    }

    // Function offloads all employees in the current session's employee list to an external txt file.
    static void SaveEmployeesToFile()
    {
        string fileName = "employees.txt";
        using (StreamWriter writer = new StreamWriter(fileName))
        {
            foreach (var emp in employees)
            {
                if (emp is FullTimeEmployee fte)
                {
                    writer.WriteLine($"FullTime|{fte.ID}|{fte.Name}|{fte.Address.Street}|{fte.Address.City}|{fte.Address.ZipCode}|{fte.MonthlySalary}");
                }
                else if (emp is PartTimeEmployee pte)
                {
                    writer.WriteLine($"PartTime|{pte.ID}|{pte.Name}|{pte.Address.Street}|{pte.Address.City}|{pte.Address.ZipCode}|{pte.HourlyRate}|{pte.HoursWorked}");
                }
            }
        }

        Console.WriteLine("\nEmployees saved to file.");
    }

    // Function handles parsing employee records from a specific file and adds them to the session's employee list.
    static void LoadEmployeesFromFile()
    {
        string fileName = "employees.txt";

        if (!File.Exists(fileName))
        {
            Console.WriteLine("\nFile not found.");
            return;
        }

        employees.Clear();

        string[] lines = File.ReadAllLines(fileName);

        foreach (string line in lines)
        {
            string[] parts = line.Split('|');
            if (parts.Length < 7) continue;

            string type = parts[0];
            int id = int.Parse(parts[1]);
            string name = parts[2];
            string street = parts[3];
            string city = parts[4];
            string zip = parts[5];

            Address addr = new Address
            {
                Street = street,
                City = city,
                ZipCode = zip
            };

            if (type == "FullTime" && decimal.TryParse(parts[6], out decimal salary))
            {
                FullTimeEmployee fte = new FullTimeEmployee
                {
                    ID = id,
                    Name = name,
                    Address = addr,
                    MonthlySalary = salary
                };

                employees.Add(fte);
            }
            else if (type == "PartTime" && parts.Length == 8 &&
                    decimal.TryParse(parts[6], out decimal rate) &&
                    int.TryParse(parts[7], out int hours))
            {
                PartTimeEmployee pte = new PartTimeEmployee
                {
                    ID = id,
                    Name = name,
                    Address = addr,
                    HourlyRate = rate,
                    HoursWorked = hours
                };

                employees.Add(pte);
            }
        }

        Console.WriteLine("\nEmployees loaded from file.");
    }
}
