using System;
using System.Linq;

namespace Curs.Data
{
    public partial class HotelDatabaseService
    {
        public static bool TryNormalizePhone(string input, out string normalized)
        {
            normalized = null;
            if (string.IsNullOrWhiteSpace(input))
                return false;

            var digits = new string(input.Where(char.IsDigit).ToArray());

            if (digits.Length == 11 && digits[0] == '8')
                digits = "7" + digits.Substring(1);
            else if (digits.Length == 10)
                digits = "7" + digits;

            if (digits.Length < 11 || digits.Length > 15)
                return false;

            normalized = "+" + digits;
            return true;
        }

        private static bool SamePhone(string storedPhone, string normalizedPhone)
        {
            return TryNormalizePhone(storedPhone, out string stored) && stored == normalizedPhone;
        }
    }
}
