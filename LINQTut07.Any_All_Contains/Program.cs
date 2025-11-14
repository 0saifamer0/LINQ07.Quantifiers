using LINQTut07.Shared;

namespace LINQTut07.Any_All_Contains
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //RunAny();

            //RunAll();

            //RunAnyAllQuerySyntax();

            //RunContains();

            Console.ReadKey();
        }

        static void RunAny()
        {
            Console.WriteLine("Run Any(): ");
            Console.WriteLine();

            var employees = Repository.LoadEmployees();

            // Check if any employee Name starts with "jac"
            var q1 = employees.Any(e => e.Name.StartsWith("jac", StringComparison.OrdinalIgnoreCase));
            Console.WriteLine($"Check if any employee Name starts with jac: {q1}");

            // Check if any employee Salary less than $10,000
            var q2 = employees.Any(e => e.Salary < 10000);
            Console.WriteLine($"Check if any employee Salary less than $10,000: {q2}");

            // Check if any employee with one Skill
            var q3 = employees.Any(e => e.Skills.Count == 1);
            Console.WriteLine($"Check if any employee with one Skill: {q3}");
        }

        static void RunAll()
        {
            Console.WriteLine("Run All(): ");
            Console.WriteLine();

            var employees = Repository.LoadEmployees();

            // Check if all employees have Email
            var q1 = employees.All(e => !string.IsNullOrWhiteSpace(e.Email));
            Console.WriteLine($"Check if all employees have Email: {q1}");

            // Check if all employees have C# listed in their skills
            var q2 = employees.All(e => e.Skills.Any(s => s == "C#"));
            Console.WriteLine($"Check if all employees have C# listed in their skills: {q2}");
        }

        static void RunAnyAllQuerySyntax()
        {
            Console.WriteLine("Run All() + Any() Query Syntax: ");
            Console.WriteLine();

            var employees = Repository.LoadEmployees();

            // Get employees with C++ skill
            var q1 = from emp in employees
                     where emp.Skills.Any(s => s == "C++")
                     select emp;
            q1.Print("Employees with C++ skill");

            // Get employees with skills have 3 characters and more
            var q2 = from emp in employees
                     where emp.Skills.All(s => s.Length >= 3)
                     select emp;
            q2.Print("Employees with skills have 3 characters and more");
        }

        static void RunContains()
        {
            Console.WriteLine("Run Contain(): ");
            Console.WriteLine();

            var employees = Repository.LoadEmployees();

            // Contains() → Instance Method
            var q1 = employees.Any(e => e.Name.Contains("ee"));
            Console.WriteLine($"Check if any employee contains 'ee' in his/her name: {q1}");

            // Contains() → Extension Method
            var e = new Employee { Email = "Cole.Cochran01@example.com" };
            var q2 = employees.Contains(e);
            Console.WriteLine($"Check if any employee object with above email is exists: {q2}");
        }
    }
}
