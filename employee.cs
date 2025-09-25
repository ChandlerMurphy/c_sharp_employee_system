public abstract class Employee
{
    public int ID { get; set; }
    public string? Name { get; set; }
    public Address Address { get; set; }

    // This method will be defined in subclasses
    public abstract decimal CalculateSalary();

    public override string ToString()
    {
        return $"ID: {ID}, Name: {Name}, Address: {Address}";
    }
}
