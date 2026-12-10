public class Manufacturer : IManufacturer
{
  private Maker _maker;
  private Country _country;
  private int _workersCount;

  public Maker Maker
  {
    get { return _maker; }
    set { _maker = value; }
  }

  public Country Country
  {
    get { return _country; }
    set { _country = value; }
  }

  public int WorkersCount
  {
    get { return _workersCount; }
    set { _workersCount = value; }
  }

  // конструктор по умолчанию 
  public Manufacturer()
  {
    _maker = Maker.MSI;
    _country = Country.Russia;
    _workersCount = 1000;
  }

  // конструктор с параметрами
  public Manufacturer(Maker maker, Country country, int workersCount)
  {
    _maker = maker;
    _country = country;
    _workersCount = workersCount;
  }
}