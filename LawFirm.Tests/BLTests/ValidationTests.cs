using System;
using NUnit.Framework;
using LawFirm.Core.Utility;

namespace LawFirm.Tests.BLTests
{
    [TestFixture]
    public class ValidationTests
    {
        // ── IsValidEmail ──
        [Test]
        public void IsValidEmail_ValidEmail_ReturnsTrue()
        {
            Assert.IsTrue(Validations.IsValidEmail("test@example.com"));
        }

        [Test]
        public void IsValidEmail_InvalidEmail_ReturnsFalse()
        {
            Assert.IsFalse(Validations.IsValidEmail("invalidemail.com"));
            Assert.IsFalse(Validations.IsValidEmail("test@.com"));
            Assert.IsFalse(Validations.IsValidEmail("@example.com"));
        }

        [Test]
        public void IsValidEmail_NullOrEmpty_ReturnsFalse()
        {
            Assert.IsFalse(Validations.IsValidEmail(""));
            Assert.IsFalse(Validations.IsValidEmail(null));
        }

        // ── IsValidPhone ──
        [Test]
        public void IsValidPhone_ValidPhone_ReturnsTrue()
        {
            Assert.IsTrue(Validations.IsValidPhone("1234567890"));
            Assert.IsTrue(Validations.IsValidPhone("+12345678901"));
        }

        [Test]
        public void IsValidPhone_InvalidPhone_ReturnsFalse()
        {
            Assert.IsFalse(Validations.IsValidPhone("123")); // Too short
            Assert.IsFalse(Validations.IsValidPhone("abcdefghij")); // Letters
            Assert.IsFalse(Validations.IsValidPhone("12345678901234567")); // Too long
        }

        [Test]
        public void IsValidPhone_NullOrEmpty_ReturnsFalse()
        {
            Assert.IsFalse(Validations.IsValidPhone(""));
            Assert.IsFalse(Validations.IsValidPhone(null));
        }

        // ── IsValidCNIC ──
        [Test]
        public void IsValidCNIC_ValidCNIC_ReturnsTrue()
        {
            Assert.IsTrue(Validations.IsValidCNIC("12345-1234567-1"));
        }

        [Test]
        public void IsValidCNIC_InvalidCNIC_ReturnsFalse()
        {
            Assert.IsFalse(Validations.IsValidCNIC("12345-1234567-A")); // Letters
            Assert.IsFalse(Validations.IsValidCNIC("1234512345671")); // Missing hyphens
            Assert.IsFalse(Validations.IsValidCNIC("12-1234567-1")); // Wrong length
        }

        [Test]
        public void IsValidCNIC_NullOrEmpty_ReturnsFalse()
        {
            Assert.IsFalse(Validations.IsValidCNIC(""));
            Assert.IsFalse(Validations.IsValidCNIC(null));
        }

        // ── IsStrongPassword ──
        [Test]
        public void IsStrongPassword_ValidPassword_ReturnsTrue()
        {
            Assert.IsTrue(Validations.IsStrongPassword("Strong123"));
        }

        [Test]
        public void IsStrongPassword_InvalidPassword_ReturnsFalse()
        {
            Assert.IsFalse(Validations.IsStrongPassword("short")); // Too short, no digits
            Assert.IsFalse(Validations.IsStrongPassword("onlyletterslongenough")); // No digits
            Assert.IsFalse(Validations.IsStrongPassword("1234567890")); // No letters
            Assert.IsFalse(Validations.IsStrongPassword("Strong 123")); // Contains space
        }

        [Test]
        public void IsStrongPassword_NullOrEmpty_ReturnsFalse()
        {
            Assert.IsFalse(Validations.IsStrongPassword(""));
            Assert.IsFalse(Validations.IsStrongPassword(null));
        }

        // ── IsValidCaseNumber ──
        [Test]
        public void IsValidCaseNumber_ValidCaseNumber_ReturnsTrue()
        {
            Assert.IsTrue(Validations.IsValidCaseNumber("LF-2023-0001"));
        }

        [Test]
        public void IsValidCaseNumber_InvalidCaseNumber_ReturnsFalse()
        {
            Assert.IsFalse(Validations.IsValidCaseNumber("lf-2023-0001")); // Lowercase lf
            Assert.IsFalse(Validations.IsValidCaseNumber("LF-23-0001")); // Year not 4 digits
            Assert.IsFalse(Validations.IsValidCaseNumber("LF-2023-1")); // Sequence not 4 digits
        }

        [Test]
        public void IsValidCaseNumber_NullOrEmpty_ReturnsFalse()
        {
            Assert.IsFalse(Validations.IsValidCaseNumber(""));
            Assert.IsFalse(Validations.IsValidCaseNumber(null));
        }

        // ── IsNullOrEmpty ──
        [Test]
        public void IsNullOrEmpty_NullOrEmptyString_ReturnsTrue()
        {
            Assert.IsTrue(Validations.IsNullOrEmpty(""));
            Assert.IsTrue(Validations.IsNullOrEmpty(null));
            Assert.IsTrue(Validations.IsNullOrEmpty("   "));
        }

        [Test]
        public void IsNullOrEmpty_ValidString_ReturnsFalse()
        {
            Assert.IsFalse(Validations.IsNullOrEmpty("Valid Text"));
        }

        // ── IsHearingDateFuture ──
        [Test]
        public void IsHearingDateFuture_FutureDate_ReturnsTrue()
        {
            Assert.IsTrue(Validations.IsHearingDateFuture(DateTime.Now.AddDays(1)));
        }

        [Test]
        public void IsHearingDateFuture_PastDate_ReturnsFalse()
        {
            Assert.IsFalse(Validations.IsHearingDateFuture(DateTime.Now.AddDays(-1)));
        }

        [Test]
        public void IsHearingDateFuture_CurrentDate_ReturnsFalse()
        {
            // Even a few milliseconds earlier is considered past
            Assert.IsFalse(Validations.IsHearingDateFuture(DateTime.Now.AddMinutes(-1)));
        }
    }
}
