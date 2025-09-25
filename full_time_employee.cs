public class FullTimeEmployee : Employee
{
    public decimal MonthlySalary { get; set; }

    public override decimal CalculateSalary()
    {
        return MonthlySalary;
    }

    public override string ToString()
    {
        return base.ToString() + $", Type: Full-Time, Monthly Salary: ${MonthlySalary}";
    }
}
