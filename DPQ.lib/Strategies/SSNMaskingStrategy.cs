using DPQ.lib.Enums;
using DPQ.lib.Interface;
using DPQ.lib.Services;
using System.Text.RegularExpressions;

namespace DPQ.lib.Strategies
{
    /// <summary>
    /// Social Security Number masking
    /// Accepts 123-45-6789, 123 45 6789 or 123456789
    /// </summary>
    public class SSNMaskingStrategy : IMaskingStrategy
    {
        private const string FullMask = "***-**-****";
        
        private static readonly Regex SsnRegex = new(
            @"^\s*(\d{3})[-\s]?(\d{2})[-\s]?(\d{4})\s*$",
            RegexOptions.Compiled);
        public bool CanHandle(EPII strategyName) => strategyName == EPII.SSN;

        public string Mask(string value, EMaskingLevel level)
        {
            if (string.IsNullOrEmpty(value)) 
                return value;

            return level switch
            {
                EMaskingLevel.None => value,
                EMaskingLevel.Partial => SsnRegex.IsMatch(value)
                    ? SsnRegex.Replace(value, "***-**-$3")   // keeps last 4 digits
                    : FullMask,                               // unrecognized format: fail safe
                EMaskingLevel.Full => FullMask,
                EMaskingLevel.Encrypted => EncryptionService.Encrypt(value),
                _ => value
            };
        }
    }
}
