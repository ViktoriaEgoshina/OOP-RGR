class Jupiter : Planet
{
    public static Jupiter Instance { get; } = new Jupiter();
    private Jupiter() : base("Юпитер", 5.2, 95, "водород и гелий") { }
}