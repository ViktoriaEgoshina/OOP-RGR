class Mercury : Planet
{
    public static Mercury Instance { get; } = new Mercury();
    private Mercury() : base("Меркурий", 0.39, 0, "нет плотной атмосферы") { }
}