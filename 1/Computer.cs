

public class Computer : IComputer, IOverclock, ICloneable
{
  private TypeofProcessor _typeofProcessor;
  private Maker _maker;
  private TypeOfOS _os;
  private double _cpuClock;
  private int _ram;
  private List<string> _installedSoft;
  private List<string> _users;
  private bool _isOverclocked;

  private static readonly Random _random = new Random(); // аналог Math.random()

  //Подписчики 
  private ComputerEventHandler _AddUser;
  private ComputerEventHandler _ChangeProcessor;
  private ComputerEventHandler _InstallNewSoft;
  private ComputerEventHandler _ChangeRam;

  // базовый конструктор
  public Computer()
  {
    _typeofProcessor = TypeofProcessor.GPU;
    _maker = Maker.Asus;
    _os = TypeOfOS.Windows;
    _cpuClock = 2.4;
    _ram = 32;
    _installedSoft = new List<string> { "Word", "Chrome", "VScode", "Telegram" };
    _users = new List<string> { "Admin", "Guest", "Victoria", "Andrey" };
    _isOverclocked = false;
  }

  // конструктор с параметрами
  public Computer(TypeofProcessor typeofProcessor, Maker maker, TypeOfOS typeOfOS, double cpuClock, int ram, List<string> installedSoft, List<string> users, bool isOvercloked)
  {
    _typeofProcessor = typeofProcessor;
    _maker = maker;
    _os = typeOfOS;
    _cpuClock = cpuClock;
    _ram = ram;
    _installedSoft = installedSoft;
    _users = users;
    _isOverclocked = isOvercloked;
  }

  public void OverclockTheComputer()
  {
    if (_isOverclocked)
    {
      Console.WriteLine("Компьютер можно разогнать только один раз");
      return;
    }

    int boost = TypeofProcessor switch
    {
      TypeofProcessor.CPU => 500,        // Если CPU -> вернуть 500
      TypeofProcessor.GPU => 800,        // Если GPU -> вернуть 800
      TypeofProcessor.NPU => 300,        // Если NPU -> вернуть 300
      _ => 0                             // Для всего остального -> вернуть 0 - аналог default в JS
    };

    _cpuClock += boost / 1000.0;
    _isOverclocked = true;
  }

  public static Computer Generate()
  {
    TypeofProcessor type = (TypeofProcessor)_random.Next(3);
    Maker maker = (Maker)_random.Next(5);
    TypeOfOS os = (TypeOfOS)_random.Next(3);

    double cpuClock = _random.Next(20, 51) / 10.0;   // от 2.0 до 5.0
    int ram = _random.Next(1, 9) * 8;                // 8, 16, ... 64

    // берём один случайный вариант из массива строк и кладём его в List<string>
    string[] softVariants = { "Word", "Chrome", "VScode", "Telegram" };
    List<string> soft = new List<string>();
    soft.Add(softVariants[_random.Next(softVariants.Length)]);

    string[] userVariants = { "Admin", "Guest", "Victoria", "Andrey" };
    List<string> users = new List<string>();
    users.Add(userVariants[_random.Next(userVariants.Length)]);

    return new Computer(type, maker, os, cpuClock, ram, soft, users, false);
  }

  public static List<Computer> Generate100()
  {
    List<Computer> computers = new List<Computer>();

    for (int i = 0; i < 100; i++)
    {
      computers.Add(Generate());
    }

    return computers;
  }

  public TypeofProcessor TypeofProcessor
  {
    get { return _typeofProcessor; }
    set { _typeofProcessor = value; }
  }
  public Maker Maker
  {
    get { return _maker; }
    set { _maker = value; }
  }

  public TypeOfOS Os
  {
    get { return _os; }
    set { _os = value; }
  }

  public double CpuClock
  {
    get { return _cpuClock; }
    set { _cpuClock = value; }
  }

  public int RAM
  {
    get { return _ram; }
    set { _ram = value; }
  }

  public List<string> InstalledSoft
  {
    get { return _installedSoft; }
    set { _installedSoft = value; }
  }

  public List<string> Users
  {
    get { return _users; }
    set { _users = value; }
  }

  // Добавление пользователя
  public event ComputerEventHandler UserAdded
  {
    add { _AddUser += value; }
    remove { _AddUser -= value; }
  }

  // Замена процессора
  public event ComputerEventHandler ProcessorChanged
  {
    add { _ChangeProcessor += value; }
    remove { _ChangeProcessor -= value; }
  }

  // Установка  ПО
  public event ComputerEventHandler SoftwareInstalled
  {
    add { _InstallNewSoft += value; }
    remove { _InstallNewSoft -= value; }
  }

  //Замена оперативы
  public event ComputerEventHandler RamChanged
  {
    add { _ChangeRam += value; }
    remove { _ChangeRam -= value; }
  }

  public void AddUser(string userName)
  {
    _users.Add(userName);
    _AddUser?.Invoke(this, "Добавлен пользователь: " + userName);
  }

  public void ChangeProcessor(TypeofProcessor newProcessor)
  {
    TypeofProcessor old = _typeofProcessor;
    _typeofProcessor = newProcessor;
    _ChangeProcessor?.Invoke(this, "Процессор заменён: " + old + " на " + newProcessor);
  }

  public void InstallSoftware(string softwareName)
  {
    _installedSoft.Add(softwareName);
    _InstallNewSoft?.Invoke(this, "Установлено ПО: " + softwareName);
  }

  public void ChangeRam(int newRam)
  {
    int old = _ram;
    _ram = newRam;
    _ChangeRam?.Invoke(this, "ОЗУ заменена: " + old + " на " + newRam + " ГБ");
  }

  //Клонирование 
  public object Clone()
  {
    return new Computer(
      _typeofProcessor, _maker, _os, _cpuClock, _ram,
      new List<string>(_installedSoft),
      new List<string>(_users),
      _isOverclocked);
  }
}


