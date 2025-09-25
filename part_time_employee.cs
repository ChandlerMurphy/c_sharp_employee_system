public class PartTimeEmployee : Employee
{
    public decimal HourlyRate { get; set; }
    public int HoursWorked { get; set; }

    public override decimal CalculateSalary()
    {
        return HourlyRate * HoursWorked;
    }

    public override string ToString()
    {
        return base.ToString() + $", Type: Part-Time, Hourly Rate: ${HourlyRate}, Hours Worked: {HoursWorked}, Total Salary: ${CalculateSalary()}";
    }
}
