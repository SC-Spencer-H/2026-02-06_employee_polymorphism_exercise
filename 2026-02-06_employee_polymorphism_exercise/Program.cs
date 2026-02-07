using App.Classes;

internal class Program
{
    static void Main()
    {
        List<Employee> employees = new List<Employee> { new Developer(), new Manager()};

        foreach (Employee employee in employees)
        {
            Console.WriteLine($"{employee.Name} bonus: ${employee.CalculateBonus()}");
        }
    }
}