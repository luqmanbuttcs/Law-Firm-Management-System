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
            Assert.That(Validations.IsValidEmail("test@example.com"), Is.True);
        }

        [Test]
        public void IsValidEmail_InvalidEmail_ReturnsFalse()
        {
            Assert.That(Validations.IsValidEmail("invalidemail.com"), Is.False);
            Assert.That(Validations.IsValidEmail("test@.com"), Is.False);
            Assert.That(Validations.IsValidEmail("@example.com"), Is.False);
        }

        [Test]
        public void IsValidEmail_NullOrEmpty_ReturnsFalse()
        {
            Assert.That(Validations.IsValidEmail(""), Is.False);
            Assert.That(Validations.IsValidEmail(null), Is.False);
        }

        // ── IsValidPhone ──
        [Test]
        public void IsValidPhone_ValidPhone_ReturnsTrue()
        {
            Assert.That(Validations.IsValidPhone("1234567890"), Is.True);
            Assert.That(Validations.IsValidPhone("+12345678901"), Is.True);
        }

        [Test]
        public void IsValidPhone_InvalidPhone_ReturnsFalse()
        {
            Assert.That(Validations.IsValidPhone("123"), Is.False); // Too short
            Assert.That(Validations.IsValidPhone("abcdefghij"), Is.False); // Letters
            Assert.That(Validations.IsValidPhone("12345678901234567"), Is.False); // Too long
        }

        [Test]
        public void IsValidPhone_NullOrEmpty_ReturnsFalse()
        {
            Assert.That(Validations.IsValidPhone(""), Is.False);
            Assert.That(Validations.IsValidPhone(null), Is.False);
        }

        // ── IsValidCNIC ──
        [Test]
        public void IsValidCNIC_ValidCNIC_ReturnsTrue()
        {
            Assert.That(Validations.IsValidCNIC("12345-1234567-1"), Is.True);
        }

        [Test]
        public void IsValidCNIC_InvalidCNIC_ReturnsFalse()
        {
            Assert.That(Validations.IsValidCNIC("12345-1234567-A"), Is.False); // Letters
            Assert.That(Validations.IsValidCNIC("1234512345671"), Is.False); // Missing hyphens
            Assert.That(Validations.IsValidCNIC("12-1234567-1"), Is.False); // Wrong length
        }

        [Test]
        public void IsValidCNIC_NullOrEmpty_ReturnsFalse()
        {
            Assert.That(Validations.IsValidCNIC(""), Is.False);
            Assert.That(Validations.IsValidCNIC(null), Is.False);
        }

        // ── IsStrongPassword ──
        [Test]
        public void IsStrongPassword_ValidPassword_ReturnsTrue()
        {
            Assert.That(Validations.IsStrongPassword("Strong123"), Is.True);
        }

        [Test]
        public void IsStrongPassword_InvalidPassword_ReturnsFalse()
        {
            Assert.That(Validations.IsStrongPassword("short"), Is.False); // Too short, no digits
            Assert.That(Validations.IsStrongPassword("onlyletterslongenough"), Is.False); // No digits
            Assert.That(Validations.IsStrongPassword("1234567890"), Is.False); // No letters
            Assert.That(Validations.IsStrongPassword("Strong 123"), Is.False); // Contains space
        }

        [Test]
        public void IsStrongPassword_NullOrEmpty_ReturnsFalse()
        {
            Assert.That(Validations.IsStrongPassword(""), Is.False);
            Assert.That(Validations.IsStrongPassword(null), Is.False);
        }

        // ── IsValidCaseNumber ──
        [Test]
        public void IsValidCaseNumber_ValidCaseNumber_ReturnsTrue()
        {
            Assert.That(Validations.IsValidCaseNumber("LF-2023-0001"), Is.True);
        }

        [Test]
        public void IsValidCaseNumber_InvalidCaseNumber_ReturnsFalse()
        {
            Assert.That(Validations.IsValidCaseNumber("lf-2023-0001"), Is.False); // Lowercase lf
            Assert.That(Validations.IsValidCaseNumber("LF-23-0001"), Is.False); // Year not 4 digits
            Assert.That(Validations.IsValidCaseNumber("LF-2023-1"), Is.False); // Sequence not 4 digits
        }

        [Test]
        public void IsValidCaseNumber_NullOrEmpty_ReturnsFalse()
        {
            Assert.That(Validations.IsValidCaseNumber(""), Is.False);
            Assert.That(Validations.IsValidCaseNumber(null), Is.False);
        }

        // ── IsNullOrEmpty ──
        [Test]
        public void IsNullOrEmpty_NullOrEmptyString_ReturnsTrue()
        {
            Assert.That(Validations.IsNullOrEmpty(""), Is.True);
            Assert.That(Validations.IsNullOrEmpty(null), Is.True);
            Assert.That(Validations.IsNullOrEmpty("   "), Is.True);
        }

        [Test]
        public void IsNullOrEmpty_ValidString_ReturnsFalse()
        {
            Assert.That(Validations.IsNullOrEmpty("Valid Text"), Is.False);
        }

        // ── IsHearingDateFuture ──
        [Test]
        public void IsHearingDateFuture_FutureDate_ReturnsTrue()
        {
            Assert.That(Validations.IsHearingDateFuture(DateTime.Now.AddDays(1)), Is.True);
        }

        [Test]
        public void IsHearingDateFuture_PastDate_ReturnsFalse()
        {
            Assert.That(Validations.IsHearingDateFuture(DateTime.Now.AddDays(-1)), Is.False);
        }

        [Test]
        public void IsHearingDateFuture_CurrentDate_ReturnsFalse()
        {
            // Even a few milliseconds earlier is considered past
            Assert.That(Validations.IsHearingDateFuture(DateTime.Now.AddMinutes(-1)), Is.False);
        }
    }
}
