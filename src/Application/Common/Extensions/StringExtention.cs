namespace RequestApproval.Application.Common.Extensions;

public static class StringExtension
{
    /// <summary>
    ///     Checks the input NationalCode With NationalCode Generation Algorithm
    /// </summary>
    /// <returns>true if valid</returns>
    public static bool IsValidNationalCode(this string input)
    {
        try
        {
            var chArray = input.ToCharArray();
            var numArray = new int[chArray.Length];
            for (var i = 0; i < chArray.Length; i++) numArray[i] = (int)char.GetNumericValue(chArray[i]);

            var num2 = numArray[9];
            var num3 =
                numArray[0] * 10 + numArray[1] * 9 + numArray[2] * 8 + numArray[3] * 7 +
                numArray[4] * 6 +
                numArray[5] * 5 + numArray[6] * 4 + numArray[7] * 3 + numArray[8] * 2;
            var num4 = num3 - num3 / 11 * 11;
            return (num4 == 0 && num2 == num4) || (num4 == 1 && num2 == 1) ||
                   (num4 > 1 && num2 == Math.Abs(num4 - 11));
        }
        catch (Exception)
        {
            return false;
        }
    }

    /// <summary>
    ///     uses persian numbers instead of english
    /// </summary>
    /// <param name="str"></param>
    /// <returns>the input text replace with persian numbers instead of english ones</returns>
    public static string En2Fa(this string str)
    {
        return str.Replace("0", "۰")
            .Replace("1", "۱")
            .Replace("2", "۲")
            .Replace("3", "۳")
            .Replace("4", "۴")
            .Replace("5", "۵")
            .Replace("6", "۶")
            .Replace("7", "۷")
            .Replace("8", "۸")
            .Replace("9", "۹");
    }

    /// <summary>
    ///     uses english numbers instead of persian
    /// </summary>
    /// <param name="str"></param>
    /// <returns>the input text replace with english numbers instead of persian ones</returns>
    public static string Fa2En(this string str)
    {
        return str.Replace("۰", "0")
            .Replace("۱", "1")
            .Replace("۲", "2")
            .Replace("۳", "3")
            .Replace("۴", "4")
            .Replace("۵", "5")
            .Replace("۶", "6")
            .Replace("۷", "7")
            .Replace("۸", "8")
            .Replace("۹", "9")
            .Replace("٠", "0")
            .Replace("١", "1")
            .Replace("٢", "2")
            .Replace("٣", "3")
            .Replace("٤", "4")
            .Replace("٥", "5")
            .Replace("٦", "6")
            .Replace("٧", "7")
            .Replace("٨", "8")
            .Replace("٩", "9");
    }

    /// <summary>
    ///     used to generate otp code
    /// </summary>
    /// <param name="count">characters count</param>
    /// <returns>random otp code</returns>
    public static string GenerateNumber(int count = 6)
    {
        var random = new Random();
        return new string(Enumerable.Repeat("0123456789", count)
            .Select(s => s[random.Next(s.Length)]).ToArray());
    }

    /// <summary>
    ///     generates a random string using english alphabets
    /// </summary>
    /// <param name="count">length of result</param>
    /// <returns>random string with desired length</returns>
    public static string GenerateRandomString(int count = 12)
    {
        var random = new Random();
        return new string(Enumerable.Repeat("qwertyuiopasdfghjklzxcvbnmQWERTYUIOPASDFGHJKLZXCVBNM", count)
            .Select(s => s[random.Next(s.Length)]).ToArray());
    }
}