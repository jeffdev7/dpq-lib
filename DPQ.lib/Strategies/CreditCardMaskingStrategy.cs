using DPQ.lib.Enums;
using DPQ.lib.Interface;
using DPQ.lib.Services;
using System.Text.RegularExpressions;

namespace DPQ.lib.Strategies
{
    /// <summary>
    /// Credit card masking
    /// </summary>
    public class CreditCardMaskingStrategy : IMaskingStrategy
    {
        public bool CanHandle(EPII strategyName) => strategyName == EPII.CREDITCARD;

        public string Mask(string value, EMaskingLevel level)
        {
            if (string.IsNullOrEmpty(value)) 
                return value;

            return level switch
            {
                EMaskingLevel.None => value,
                EMaskingLevel.Partial => Regex.Replace(value, @"(\d{4})\s?(\d{4})\s?(\d{4})\s?(\d{4})", "**** **** **** $4"),
                EMaskingLevel.Full => "**** **** **** ****",
                EMaskingLevel.Encrypted => EncryptionService.Encrypt(value),
                _ => value
            };
        }
    }
}
