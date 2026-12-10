class Mars : Planet
{
    public static Mars Instance { get; } = new Mars();
    private Mars() : base("Марс", 1.52, 2, "разреженный CO2") { }
}