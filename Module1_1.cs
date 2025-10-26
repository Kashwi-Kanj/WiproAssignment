using System;
using System.Collections;

public class Employee
{
    public string EmployeeId { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public double Salary { get; set; }

    public Employee(string employeeId, string name, int age, double salary)
    {
        EmployeeId = employeeId;
        Name = name;
        Age = age;
        Salary = salary;
    }
}

public class EmployeeDAL
{
    private ArrayList employeeList;

    public EmployeeDAL()
    {
        employeeList = new ArrayList();
    }

    public bool AddEmployee(Employee e)
    {
        if (e == null) return false;
        
        try
        {
            employeeList.Add(e);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public bool DeleteEmployee(string id)
    {
        Employee employeeToDelete = null;
        
        foreach (Employee e in employeeList)
        {
            if (e.EmployeeId.Equals(id, StringComparison.OrdinalIgnoreCase))
            {
                employeeToDelete = e;
                break;
            }
        }

        if (employeeToDelete != null)
        {
            employeeList.Remove(employeeToDelete);
            return true;
        }
        
        return false;
    }

    public string SearchEmployee(string id)
    {
        foreach (Employee e in employeeList)
        {
            if (e.EmployeeId.Equals(id, StringComparison.OrdinalIgnoreCase))
            {
                return e.Name;
            }
        }

        return null;
    }

    public ArrayList GetAllEmployees()
    {
        return employeeList;
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        EmployeeDAL dal = new EmployeeDAL();

        Employee emp1 = new Employee("A101", "Alice Johnson", 30, 55000.00);
        Employee emp2 = new Employee("B202", "Bob Smith", 25, 48000.50);
        Employee emp3 = new Employee("C303", "Charlie Brown", 45, 72000.75);
        
        dal.AddEmployee(emp1);
        dal.AddEmployee(emp2);
        dal.AddEmployee(emp3);

        Console.WriteLine("--- Employee Management System Test ---");
        Console.WriteLine($"Total Employees Added: {dal.GetAllEmployees().Count}");

        string searchId = "B202";
        string name = dal.SearchEmployee(searchId);
        Console.WriteLine($"\nSearching for {searchId}: {name ?? "Not Found"}");

        Console.WriteLine("\n--- All Employees Before Deletion ---");
        ArrayList allEmps = dal.GetAllEmployees();
        foreach (Employee e in allEmps)
        {
            Console.WriteLine($"ID: {e.EmployeeId}, Name: {e.Name}, Salary: {e.Salary:C}");
        }

        string deleteId = "A101";
        bool isDeleted = dal.DeleteEmployee(deleteId);
        Console.WriteLine($"\nDeletion of {deleteId} successful: {isDeleted}");

        Console.WriteLine("\n--- All Employees After Deletion ---");
        allEmps = dal.GetAllEmployees();
        foreach (Employee e in allEmps)
        {
            Console.WriteLine($"ID: {e.EmployeeId}, Name: {e.Name}, Salary: {e.Salary:C}");
        }
    }
}
