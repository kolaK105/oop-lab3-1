using System.Text.RegularExpressions;

namespace Lab31_Variant7
{
    public static class DataValidator
    {
        public static bool IsValidName(string value) =>
            !string.IsNullOrWhiteSpace(value) && Regex.IsMatch(value, @"^[А-ЯІЇЄҐA-Z][а-яіїєґa-z'-]{1,29}$");

        public static bool IsValidStudentId(string value) =>
            !string.IsNullOrWhiteSpace(value) && Regex.IsMatch(value, @"^[A-Z]{2}\d{6}$");

        public static bool IsValidPassport(string value) =>
            !string.IsNullOrWhiteSpace(value) && Regex.IsMatch(value, @"^([A-Z]{2}\d{6}|\d{9})$");

        public static bool IsValidCode(string value) =>
            !string.IsNullOrWhiteSpace(value) && Regex.IsMatch(value, @"^[A-Z0-9]{4,10}$");
    }
}