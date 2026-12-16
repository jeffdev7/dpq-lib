using DPQ.lib.Enums;
using DPQ.lib.Interface;
using DPQ.lib.Services;
using System.Text.RegularExpressions;

namespace DPQ.lib.Strategies
{
    /// <summary>
    /// Phone masking
    /// </summary>
    public class PhoneMaskingStrategy : IMaskingStrategy
    {
        public bool CanHandle(EPII strategyName) => strategyName == EPII.PHONE;

        public string Mask(string value, EMaskingLevel level)
        {
            if (string.IsNullOrEmpty(value)) 
                return value;

            return level switch
            {
                EMaskingLevel.None => value,
                EMaskingLevel.Partial => Regex.Replace(value, @"(\d{4})-?(\d{4})", "****-$2"),
                EMaskingLevel.Full => "(***) ****-****",
                EMaskingLevel.Encrypted => EncryptionService.Encrypt(value),
                _ => value
            };
        }
    }
}
