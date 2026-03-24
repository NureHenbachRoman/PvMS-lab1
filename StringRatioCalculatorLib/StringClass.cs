namespace StringRatioCalculatorLib;

public class StringClass
{
    public string? ProcessString(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return null;
        }

        int totalChars = value.Length;
        int spaceCount = value.Count(c => c == ' ');

        if (spaceCount == 0)
        {
            return $"Символів: {totalChars}. Пробілів немає (ділення на нуль неможливе).";
        }

        double ratio = (double)totalChars / spaceCount;

        return $"Символів: {totalChars}, Пробілів: {spaceCount}. Співвідношення: {Math.Round(ratio, 2)}";
    }
}