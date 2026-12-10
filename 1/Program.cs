// Создаём коллекцию и кладём в неё результат Generate100
List<Computer> computers = Computer.Generate100();

// по типу процессора
List<Computer> byProcessor = new List<Computer>();

foreach (Computer c in computers)
{
  if (c.TypeofProcessor == TypeofProcessor.CPU)
  {
    byProcessor.Add(c);
  }
}

// по типу процессора и производителю
List<Computer> byProcessorAndMaker = new List<Computer>();

foreach (Computer c in computers)
{
  if (c.TypeofProcessor == TypeofProcessor.CPU && c.Maker == Maker.Asus)
  {
    byProcessorAndMaker.Add(c);
  }
}

// по пользователям и объёму оперативной памяти
List<Computer> byUsersAndRam = new List<Computer>();

foreach (Computer c in computers)
{
  if (c.Users.Contains("Admin") && c.RAM >= 16)
  {
    byUsersAndRam.Add(c);
  }
}

// Сортировка по процессору
List<Computer> sortedProcessor = new List<Computer>(computers);
sortedProcessor.Sort((a, b) => a.TypeofProcessor.CompareTo(b.TypeofProcessor));

// Сортировка по процессору и производителю
List<Computer> sorted = new List<Computer>(computers);
sorted.Sort((a, b) =>
{
  int result = a.TypeofProcessor.ToString().CompareTo(b.TypeofProcessor.ToString());
  if (result == 0)
  {
    result = a.Maker.ToString().CompareTo(b.Maker.ToString());
  }
  return result;
});


// Console.WriteLine("Все сгенерированные компьютеры:");
// foreach (Computer c in computers)
// {
//   Console.WriteLine(c.Maker + " | " + c.TypeofProcessor + " | " + c.Os + " | " + c.CpuClock + " ГГц | " + c.RAM + " ГБ");
// }

// Фильтрация без LINQ
Console.WriteLine("===== Фильтрация (без LINQ) =====");
Console.WriteLine("По процессору: " + byProcessor.Count);
Console.WriteLine("По процессору и производителю: " + byProcessorAndMaker.Count);
Console.WriteLine("По пользователям и ОЗУ: " + byUsersAndRam.Count);


Console.WriteLine();
Console.WriteLine("===== Сортировка по процессору (без LINQ) =====");
foreach (Computer c in sortedProcessor)
{
  Console.WriteLine(c.TypeofProcessor + " | " + c.Maker);
}

Console.WriteLine();
Console.WriteLine("===== Сортировка по процессору и производителю (без LINQ) =====");
foreach (Computer c in sorted)
{
  Console.WriteLine(c.TypeofProcessor + " | " + c.Maker);
}

List<Manufacturer> manufacturers = new List<Manufacturer>
{
  new Manufacturer(Maker.Apple, Country.USA, 20000),
  new Manufacturer(Maker.MSI, Country.Russia, 12000),
  new Manufacturer(Maker.Asus, Country.Japan, 18000)
};
// Console.WriteLine("Производители:");

// foreach (Manufacturer m in manufacturers)
// {
//   Console.WriteLine(m.Maker + " | " + m.Country + " | " + m.WorkersCount + " сотрудников");
// }


// Внутреннее соединение
Console.WriteLine();
Console.WriteLine("===== Внутреннее соединение =====");
foreach (Computer c in computers)
{
  foreach (Manufacturer m in manufacturers)
  {
    if (c.Maker == m.Maker)
    {
      Console.WriteLine(c.Maker + " | " + c.RAM + " ГБ | " + m.Country + " | " + m.WorkersCount + " сотрудников");
    }
  }
}

Console.WriteLine();
Console.WriteLine("===== Удаление русских букв =====");
string text = "Hello Привет Кошка Cat";
Console.WriteLine(text.RemoveRussianLetters());

//LINQ
// По типу процессора
List<Computer> byProcessorLINQ = computers
  .Where(c => c.TypeofProcessor == TypeofProcessor.CPU)
  .ToList();

// По типу процессора и производителю
List<Computer> byProcessorAndMakerLINQ = computers
  .Where(c => c.TypeofProcessor == TypeofProcessor.CPU && c.Maker == Maker.Asus)
  .ToList();

// По пользователям и объёму оперативной памяти
List<Computer> byUsersAndRamLINQ = computers
  .Where(c => c.Users.Contains("Admin") && c.RAM >= 16)
  .ToList();

//Select
Console.WriteLine();
Console.WriteLine("===== Select: частота, ОЗУ, ПО =====");
var result = computers.Select(c => new { CpuClock = (int)c.CpuClock, c.RAM, c.InstalledSoft });
foreach (var item in result)
{
  Console.WriteLine(item.CpuClock + " | " + item.RAM + " ГБ | " + string.Join(", ", item.InstalledSoft));
}

// по типу процессора
List<Computer> sortedByProcessorLINQ = computers
  .OrderBy(c => c.TypeofProcessor.ToString())
  .ToList();

// по типу процессора и производителю
List<Computer> sortedByProcessorAndMakerLINQ = computers
  .OrderBy(c => c.TypeofProcessor.ToString())
  .ThenBy(c => c.Maker.ToString())
  .ToList();

Console.WriteLine();
Console.WriteLine("===== Сортировка по процессору (LINQ) =====");
foreach (Computer c in sortedByProcessorLINQ)
{
  Console.WriteLine(c.TypeofProcessor + " | " + c.Maker);
}

Console.WriteLine();
Console.WriteLine("===== Сортировка по процессору и производителю (LINQ) =====");
foreach (Computer c in sortedByProcessorAndMakerLINQ)
{
  Console.WriteLine(c.TypeofProcessor + " | " + c.Maker);
}

Console.WriteLine();
Console.WriteLine("===== Фильтры (LINQ) =====");
Console.WriteLine("LINQ по процессору: " + byProcessorLINQ.Count);
Console.WriteLine("LINQ по процессору и производителю: " + byProcessorAndMakerLINQ.Count);
Console.WriteLine("LINQ по пользователям и ОЗУ: " + byUsersAndRamLINQ.Count);

//Внутреннее соединение 
var joined = computers.Join(
  manufacturers,
  c => c.Maker,
  m => m.Maker,
  (c, m) => new { c.Maker, c.RAM, m.Country, m.WorkersCount }
);

Console.WriteLine();
Console.WriteLine("===== Внутреннее соединение (LINQ Join) =====");

foreach (var item in joined)
{
  Console.WriteLine(item.Maker + " | " + item.RAM + " ГБ | " + item.Country + " | " + item.WorkersCount + " сотрудников");
}

Console.WriteLine("Компьютеров всего: " + computers.Count);
Console.WriteLine("Строк в соединении: " + joined.Count());

// Разгон
Console.WriteLine();
Console.WriteLine("===== Разгон компьютера =====");
Computer pc = new Computer();
Console.WriteLine("До разгона: " + pc.CpuClock);
pc.OverclockTheComputer();
Console.WriteLine("После разгона: " + pc.CpuClock);
pc.OverclockTheComputer(); 

//События
Console.WriteLine();
Console.WriteLine("================== События. РГР -2 =====================");
Computer comp = new Computer();

// add: подписка на события
comp.UserAdded += PrintEvent;
comp.ProcessorChanged += PrintEvent;
comp.SoftwareInstalled += PrintEvent;
comp.RamChanged += PrintEvent;

comp.AddUser("Михаил");
comp.ChangeProcessor(TypeofProcessor.NPU);
comp.InstallSoftware("WebStorm");
comp.ChangeRam(64);

// remove: отписка от события, сообщений быть не должно
comp.UserAdded -= PrintEvent;
comp.ProcessorChanged -= PrintEvent;
comp.SoftwareInstalled -= PrintEvent;
comp.RamChanged -= PrintEvent;

comp.AddUser("Пётр");
comp.ChangeProcessor(TypeofProcessor.CPU);
comp.InstallSoftware("Zona");
comp.ChangeRam(16);

static void PrintEvent(Computer sender, string info)
{
  Console.WriteLine("Событие - " + info);
}

//Проверка клонирования
Computer original = new Computer();
Computer copy = (Computer)original.Clone();   // приведение: Clone возвращает object

copy.RAM = 64;
copy.AddUser("Maria");
copy.InstallSoftware("Steam");

Console.WriteLine("ОЗУ: " + original.RAM + " и " + copy.RAM);                         // 32 и 64
Console.WriteLine("Пользователей: " + original.Users.Count + " и " + copy.Users.Count); // 4 и 5
Console.WriteLine("Один объект? " + ReferenceEquals(original, copy));                   // False