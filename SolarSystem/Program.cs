class Program
{
  static void Main()
  {
    var planets = new List<Planet>
        {
            Mercury.Instance, Earth.Instance, Mars.Instance, Jupiter.Instance,
        };

    foreach (var p in planets)
    {
      p.Move();
      p.Print();
    }

    Earth a = Earth.Instance;
    Earth b = Earth.Instance;

    a.Move();
    Console.WriteLine("a и b один объект: " + ReferenceEquals(a, b));
    Console.WriteLine("Дней у a: " + a.DaysPassed + ", у b: " + b.DaysPassed);   
  }
}
