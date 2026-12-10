public class Car
{
  public string Brand;
  protected int Power;
  private string _vinCode;

  public string Model { get; set; }
  protected int Speed { get; set; }
  private int Fuel { get; set; }

  //Базовый

  public Car()
  {
    Brand = "KIA";
    Power = 370;
    _vinCode = "123456789QGETG";
    Model = "Stinger";
    Speed = 270;
    Fuel = 60;
  }

  // С параметрами
  public Car(string brand, int power, string vin, string model, int speed, int fuel)
  {
    Brand = brand;
    Power = power;
    _vinCode = vin;
    Model = model;
    Speed = speed;
    Fuel = fuel;
  }

  public string Info()
  {
    return $"{Brand} {Model}, максимальная скорость: {Speed} км/ч, мощность: {Power}";
  }

  protected string ChangePower(int power)
  {
    if (power == 247)
    {
      Speed = 240;
      Power = power;
    } else
    {
      return $"Другой версии не предусмотрено";
    }
    return $"Более слабая версия с {power} л. с, максимальная скорость теперь {Speed} км/ч";
  }

  private string TechInfo()
  {
    return $"VIN={_vinCode}, объем бака={Fuel} л";
  }
}