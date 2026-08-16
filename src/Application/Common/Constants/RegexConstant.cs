namespace RequestApproval.Application.Common.Constants;

internal static class RegexConstant
{
    public const string Email = @"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$";
    public const string Numeric = @"[0-9]";
    public const string EnglishAlphabet = @"^[0-9A-Za-z ]+$";

    /// <summary>
    ///     does not allow any white space in a string
    /// </summary>
    public const string NoWhiteSpace = @"\A\S+\z";

    /// <summary>
    ///     requires alphabets and digits and specialcharacter only
    /// </summary>
    public const string Password = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$#!%*?&])[A-Za-z\d@$#!%*?&]{8,}$";

    public const string GuId = @"[({]?[a-fA-F0-9]{8}[-]?([a-fA-F0-9]{4}[-]?){3}[a-fA-F0-9]{12}[})]?";

    public static class Telephone
    {
        public const string LandlineNumber = @"^0\d{2,3}\d{8}";

        public const string PhoneNumber =
            "^(?:(\u0660\u0669[\u0660-\u0669][\u0660-\u0669]{8})|(\u06F0\u06F9[\u06F0-\u06F9][\u06F0-\u06F9]{8})|(09[0-9][0-9]{8}))$";
    }

    public static class BankConstant
    {
        // Regular expression pattern for validating IBAN numbers
        public const string IBanPattern = @"^[IR]{2}[0-9]{24}$";

        // Regular expression pattern for validating Account numbers
        public const string AccountNumberPattern = @"^\d+([\/.-]\d+)*$";


        // Regular expression pattern for validating Card numbers
        public const string CardNumberPattern = @"^\d{16}$";
    }
}