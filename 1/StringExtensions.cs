public static class StringExtensions
{
  public static string RemoveRussianLetters(this string text)
  {
    string result = "";

    foreach (char c in text)
    {
      bool isRussian = (c >= 'А' && c <= 'я') || c == 'Ё' || c == 'ё'; // буквы идут в таблице символов подряд: заглавные А–Я и затем строчные а–я. Поэтому проверка c >= 'А' && c <= 'я' захватывает все эти буквы сразу. Буквы Ё и ё стоят в таблице отдельно, поэтому проверяем их через ||

      if (!isRussian)
      {
        result += c;
      }
    }

    return result;
  }
}
