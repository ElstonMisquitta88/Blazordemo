namespace RoundtheCodeMethod;

public static class NumberHelper
{
    public static bool IsOddNumber(int number)
    {
        return number % 2 ==1;
    }

    public static bool IsEvenNumber(int number)
    {
        return number % 2 == 0;
    }

    public static string RatingScore(int score)
    {
        if (score >= 90)
        {
            return "A";
        }
        else if (score >= 80)
        {
            return "B";
        }
        else if (score >= 70)
        {
            return "C";
        }
        else if (score >= 60)
        {
            return "D";
        }
        else
        {
            return "F";
        }
    }
}
