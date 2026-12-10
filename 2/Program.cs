public delegate double MyDel(int[] a);

public class Program
{
  // Анонимный метод хранится в статическом поле делегата
  public static MyDel AverageArr = delegate (int[] a) // delegate (int[] a) function expression 
  {
    if (a.Length == 0)
    {
      return 0;
    }

    int sum = 0;
    foreach (int x in a)
    {
      sum += x;
    }
    //(double)sum называется приведением типа. Она превращает значение sum в double для этого вычисления. 
    return (double)sum / a.Length;
  };

  public static void Main(string[] args)
  {
    int[] numbers = { 1, 2, 3, 4 };
    Console.WriteLine("Среднее: " + AverageArr(numbers));
  }
}
