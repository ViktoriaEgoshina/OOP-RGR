using System.Reflection;

Assembly asm = Assembly.LoadFrom(AppContext.BaseDirectory + "CarLibrary.dll");
Type type = asm.GetType("Car")!;

//Public	публичные члены, NonPublic	protected и private, Instance	члены объекта, не статические, DeclaredOnly	только описанные в Car, без унаследованных от object
//без DeclaredOnly в методах добавились бы ToString, Equals, GetHashCode и другие, унаследованные от object
BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic
                   | BindingFlags.Instance | BindingFlags.DeclaredOnly;

Console.WriteLine("Класс: " + type.Name);

Console.WriteLine("--- Поля ---");
foreach (FieldInfo f in type.GetFields(flags))
{
  Console.WriteLine(f.FieldType.Name + " " + f.Name);
}

Console.WriteLine("--- Свойства ---");
foreach (PropertyInfo p in type.GetProperties(flags))
{
  Console.WriteLine(p.PropertyType.Name + " " + p.Name);
}

Console.WriteLine("--- Методы ---");
foreach (MethodInfo m in type.GetMethods(flags))
{
  Console.WriteLine(m.ReturnType.Name + " " + m.Name);
}

// Базовый конструктор: параметров нет
ConstructorInfo baseCtor = type.GetConstructor(Type.EmptyTypes)!;
object carBase = baseCtor.Invoke(null);

// Конструктор с параметрами: сначала типы параметров, потом значения
Type[] paramTypes = { typeof(string), typeof(int), typeof(string), typeof(string), typeof(int), typeof(int) };
ConstructorInfo paramCtor = type.GetConstructor(paramTypes)!;

object[] values = { "BMW", 340, "VIN999", "M340i", 250, 59 };
object carCustom = paramCtor.Invoke(values);

// Чтение
Console.WriteLine("Brand до: " + type.GetField("Brand", flags)!.GetValue(carCustom));
Console.WriteLine("Model до: " + type.GetProperty("Model", flags)!.GetValue(carCustom));

// Изменение
type.GetField("Brand", flags)!.SetValue(carCustom, "Audi");
type.GetField("_vinCode", flags)!.SetValue(carCustom, "NEWVIN777");
type.GetProperty("Model", flags)!.SetValue(carCustom, "A5");
type.GetProperty("Speed", flags)!.SetValue(carCustom, 240);

// Чтение после изменения
Console.WriteLine("Brand после: " + type.GetField("Brand", flags)!.GetValue(carCustom));
Console.WriteLine("Model после: " + type.GetProperty("Model", flags)!.GetValue(carCustom));

Console.WriteLine(type.GetMethod("Info", flags)!.Invoke(carCustom, null));
Console.WriteLine(type.GetMethod("ChangePower", flags)!.Invoke(carCustom, new object[] { 247 }));
Console.WriteLine(type.GetMethod("TechInfo", flags)!.Invoke(carCustom, null));

