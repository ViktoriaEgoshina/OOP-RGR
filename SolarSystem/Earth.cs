class Earth : Planet
{
    public static Earth Instance { get; } = new Earth();
    private Earth() : base("Земля", 1.0, 1, "N2 + O2") { }
}