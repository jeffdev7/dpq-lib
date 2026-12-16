using DPQ.lib.Enums;
using DPQ.lib.Interface;
using DPQ.lib.Services;
using System.Text.RegularExpressions;

namespace DPQ.lib.Strategies
{
    /// <summary>
    /// CPF masking
    /// Accepts 123.456.789-09 or 12345678909
    /// </summary>
    public class CPFMaskingStrategy : IMaskingStrategy
    {
        private const string FullMask = "***.***.***-**";

        private static readonly Regex CpfRegex = new(
            @"^\s*(\d{3})\.?(\d{3})\.?(\d{3})-?(\d{2})\s*$",
            RegexOptions.Compiled);
        public bool CanHandle(EPII strategyName) => strategyName == EPII.CPF;

        public string Mask(string value, EMaskingLevel level)
        {
            if (string.IsNullOrEmpty(value)) 
                return value;

            return level switch
            {
                EMaskingLevel.None => value,
                EMaskingLevel.Partial => CpfRegex.IsMatch(value)
                               ? CpfRegex.Replace(value, "***.***.***-$4")   // keeps the 2 check digits
                               : FullMask,
                EMaskingLevel.Full => FullMask,
                EMaskingLevel.Encrypted => EncryptionService.Encrypt(value),
                _ => value
            };
        }
    }
}
