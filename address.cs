public struct Address
{
    public string Street;
    public string City;
    public string ZipCode;

    public override string ToString()
    {
        return $"{Street}, {City}, {ZipCode}";
    }
}
