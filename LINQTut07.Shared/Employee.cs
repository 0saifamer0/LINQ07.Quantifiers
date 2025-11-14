namespace LINQTut07.Shared
{
    public class Employee
    {
        public string EmployeeNo { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public decimal Salary { get; set; }

        public List<string> Skills { get; set; } = new List<string>();

        public override string ToString()
        {

            return
                    $"" +
                    $"{EmployeeNo.PadRight(13, ' ')}\t" +
                    $"{Name.PadRight(20, ' ')}\t" +
                    $"{Email.PadRight(32, ' ')}\t" +
                    $"{String.Format("{0:C0}", Salary)}  " +
                    $"[ {string.Join(", ", Skills)} ]";
        }

        public override bool Equals(object? obj)
        {
            if (obj is null || !this.GetType().Equals(obj.GetType()))
                return false;

            Employee e = (Employee)obj;

            return this.Email.Equals(e.Email);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Email);
        }
    }
}