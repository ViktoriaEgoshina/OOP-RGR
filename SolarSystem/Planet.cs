class Planet : IOrbitable, IInfo
{
    public string Name { get; }
    public double DistanceAu { get; }
    public int Moons { get; }
    public string Atmosphere { get; }
    public int DaysPassed { get; private set; }

    protected Planet(string name, double distanceAu, int moons, string atmosphere)
    {
        Name = name;
        DistanceAu = distanceAu;
        Moons = moons;
        Atmosphere = atmosphere;
    }

    public void Move() => DaysPassed += 10;

    public void Print() =>
        Console.WriteLine($"{Name}: расстояние от планеты до солннца - {DistanceAu} а.е., спутников {Moons}, дней {DaysPassed}, {Atmosphere}");
}