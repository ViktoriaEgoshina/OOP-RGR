namespace _2.Tests;

public class Tests
{
  [Test]
  public void AverageWithSameValues()
  {
    int[] numbers = { 2, 2, 2 };

    double result = Program.AverageArr(numbers);

    Assert.That(result, Is.EqualTo(2.0));
  }

  [Test]
  public void AverageWithDifferentValues()
  {
    int[] numbers = { 1, 2, 3 };

    double result = Program.AverageArr(numbers);

    Assert.That(result, Is.EqualTo(2.0));
  }


  [Test]
  public void AverageReturnDouble()
  {
    int[] numbers = { 1, 2 };

    double result = Program.AverageArr(numbers);

    Assert.That(result, Is.EqualTo(1.5));
  }


  [Test]
  public void AverageWithEmpty()
  {
    int[] numbers = { };

    double result = Program.AverageArr(numbers);

    Assert.That(result, Is.EqualTo(0.0));
  }

  [Test]
  public void AverageWithOneNumber()
  {
    int[] numbers = { 17 };

    double result = Program.AverageArr(numbers);

    Assert.That(result, Is.EqualTo(17.0));
  }

  [Test]
  public void AverageWithNegativeNumbers()
  {
    int[] numbers = { -1, -2, -3 };

    double result = Program.AverageArr(numbers);

    Assert.That(result, Is.EqualTo(-2.0));
  }

  [Test]
  public void AverageWithZeroNumbers()
  {
    int[] numbers = { 0, 0, 0, 0, 0, 0, 0 };

    double result = Program.AverageArr(numbers);

    Assert.That(result, Is.EqualTo(0));
  }

  [Test]
  public void AverageWithPositiveAndNegativeNumbers()
  {
    int[] numbers = { 1, 2, -4, 15, 0 };

    double result = Program.AverageArr(numbers);

    Assert.That(result, Is.EqualTo(2.8).Within(0.0001));
  }


  [Test]
  public void AverageWithBigNumbers()
  {
    int[] numbers = { 1000000, 2000000 };

    double result = Program.AverageArr(numbers);

    Assert.That(result, Is.EqualTo(1500000.0));
  }

  [Test]
  public void AverageWithRepeatingFraction()
  {
    int[] numbers = { 3, 3, 4 };

    double result = Program.AverageArr(numbers);

    Assert.That(result, Is.EqualTo(3.333).Within(0.001));
  }
}
