using System;
using System.Text.RegularExpressions;

namespace LawFirm.Core.Utility
{
    /// <summary>
    /// Provides static validation methods for common data formats used
    /// throughout the Law Firm Management System.
    /// Each method returns <c>true</c> if the input is valid, <c>false</c> otherwise.
    /// </summary>
    /// <remarks>
    /// SRP: This class is solely responsible for input validation logic.
    /// OCP: New validation rules are added as new methods without modifying existing ones.
    /// </remarks>
    public static class Validations
    {
        // ────────────────────────────────────────────
        // Compiled regex patterns (compiled once, reused)
        // ────────────────────────────────────────────

        private static readonly Regex EmailRegex = new Regex(
            @"^[a-zA-Z0-9._%+\-]+@[a-zA-Z0-9.\-]+\.[a-zA-Z]{2,}$",
            RegexOptions.Compiled);

        private static readonly Regex PhoneRegex = new Regex(
            @"^\+?\d{7,15}$",
            RegexOptions.Compiled);

        private static readonly Regex CnicRegex = new Regex(
            @"^\d{5}-\d{7}-\d{1}$",
            RegexOptions.Compiled);

        private static readonly Regex CaseNumberRegex = new Regex(
            @"^LF-\d{4}-\d{4}$",
            RegexOptions.Compiled);

        private static readonly Regex StrongPasswordRegex = new Regex(
            @"^(?=.*[a-zA-Z])(?=.*\d)\S{6,20}$",
            RegexOptions.Compiled);

        // ────────────────────────────────────────────
        // Validation Methods
        // ────────────────────────────────────────────

        /// <summary>
        /// Validates whether the given string is a properly formatted email address.
        /// </summary>
        /// <param name="email">The email address to validate.</param>
        /// <returns>
        /// <c>true</c> if <paramref name="email"/> matches the pattern
        /// <c>user@domain.tld</c>; otherwise, <c>false</c>.
        /// </returns>
        /// <example>
        /// <code>
        /// Validations.IsValidEmail("john@lawfirm.com");  // true
        /// Validations.IsValidEmail("not-an-email");       // false
        /// </code>
        /// </example>
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            return EmailRegex.IsMatch(email);
        }

        /// <summary>
        /// Validates whether the given string is a valid phone number.
        /// Accepts an optional leading '+' followed by 7–15 digits.
        /// </summary>
        /// <param name="phone">The phone number to validate.</param>
        /// <returns>
        /// <c>true</c> if <paramref name="phone"/> matches the pattern
        /// <c>+?XXXXXXX</c> (7–15 digits); otherwise, <c>false</c>.
        /// </returns>
        /// <example>
        /// <code>
        /// Validations.IsValidPhone("+923001234567");  // true
        /// Validations.IsValidPhone("12345");           // false (too short)
        /// </code>
        /// </example>
        public static bool IsValidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;

            return PhoneRegex.IsMatch(phone);
        }

        /// <summary>
        /// Validates whether the given string is a valid Pakistani CNIC number.
        /// Expected format: <c>XXXXX-XXXXXXX-X</c> (5 digits, dash, 7 digits, dash, 1 digit).
        /// </summary>
        /// <param name="cnic">The CNIC number to validate.</param>
        /// <returns>
        /// <c>true</c> if <paramref name="cnic"/> matches the format
        /// <c>12345-1234567-1</c>; otherwise, <c>false</c>.
        /// </returns>
        /// <example>
        /// <code>
        /// Validations.IsValidCNIC("35202-1234567-9");  // true
        /// Validations.IsValidCNIC("3520212345679");     // false (no dashes)
        /// </code>
        /// </example>
        public static bool IsValidCNIC(string cnic)
        {
            if (string.IsNullOrWhiteSpace(cnic))
                return false;

            return CnicRegex.IsMatch(cnic);
        }

        /// <summary>
        /// Validates whether the given password meets strength requirements:
        /// 6–20 characters, at least one letter, at least one digit, and no spaces.
        /// </summary>
        /// <param name="pwd">The password to validate.</param>
        /// <returns>
        /// <c>true</c> if <paramref name="pwd"/> satisfies all strength criteria;
        /// otherwise, <c>false</c>.
        /// </returns>
        /// <example>
        /// <code>
        /// Validations.IsStrongPassword("Admin1");     // true
        /// Validations.IsStrongPassword("abc");         // false (too short, no digit)
        /// Validations.IsStrongPassword("hello world1"); // false (contains space)
        /// </code>
        /// </example>
        public static bool IsStrongPassword(string pwd)
        {
            if (string.IsNullOrWhiteSpace(pwd))
                return false;

            return StrongPasswordRegex.IsMatch(pwd);
        }

        /// <summary>
        /// Validates whether the given string matches the law firm case number format.
        /// Expected format: <c>LF-YYYY-NNNN</c> (e.g., LF-2026-0001).
        /// </summary>
        /// <param name="num">The case number to validate.</param>
        /// <returns>
        /// <c>true</c> if <paramref name="num"/> matches the format
        /// <c>LF-XXXX-XXXX</c>; otherwise, <c>false</c>.
        /// </returns>
        /// <example>
        /// <code>
        /// Validations.IsValidCaseNumber("LF-2026-0042");  // true
        /// Validations.IsValidCaseNumber("CASE-2026-01");   // false
        /// </code>
        /// </example>
        public static bool IsValidCaseNumber(string num)
        {
            if (string.IsNullOrWhiteSpace(num))
                return false;

            return CaseNumberRegex.IsMatch(num);
        }

        /// <summary>
        /// Checks whether the given string is null, empty, or consists only of whitespace.
        /// A convenience wrapper around <see cref="string.IsNullOrWhiteSpace"/>.
        /// </summary>
        /// <param name="val">The string to check.</param>
        /// <returns>
        /// <c>true</c> if <paramref name="val"/> is null, empty, or whitespace;
        /// otherwise, <c>false</c>.
        /// </returns>
        public static bool IsNullOrEmpty(string val)
        {
            return string.IsNullOrWhiteSpace(val);
        }

        /// <summary>
        /// Validates whether the given <see cref="DateTime"/> represents a meaningful date
        /// (i.e., is not <see cref="DateTime.MinValue"/>).
        /// </summary>
        /// <param name="date">The date to validate.</param>
        /// <returns>
        /// <c>true</c> if <paramref name="date"/> is not equal to
        /// <see cref="DateTime.MinValue"/>; otherwise, <c>false</c>.
        /// </returns>
        public static bool IsValidDate(DateTime date)
        {
            return date != DateTime.MinValue;
        }

        /// <summary>
        /// Checks whether the given date is strictly in the future.
        /// Used to validate hearing dates that must be scheduled ahead of time.
        /// </summary>
        /// <param name="date">The hearing date to validate.</param>
        /// <returns>
        /// <c>true</c> if <paramref name="date"/> is later than the current
        /// date and time (<see cref="DateTime.Now"/>); otherwise, <c>false</c>.
        /// </returns>
        public static bool IsHearingDateFuture(DateTime date)
        {
            return date > DateTime.Now;
        }
    }
}
