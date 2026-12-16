using DPQ.lib.Enums;
using DPQ.lib.Interface;
using DPQ.lib.Strategies;

namespace DPQ.lib.Services
{
    /// <summary>
    /// Service for masking data
    /// </summary>
    public class MaskingService
    {
        private readonly List<IMaskingStrategy> _strategies = new();
        /// <summary>
        /// <para>MaskingService would be the main and the most straightforward function for masking</para>
        /// </summary>
        public MaskingService()
        {
            RegisterDefaultStrategies();
        }

        private void RegisterDefaultStrategies()
        {
            _strategies.Add(new CPFMaskingStrategy());
            _strategies.Add(new EmailMaskingStrategy());
            _strategies.Add(new PhoneMaskingStrategy());
            _strategies.Add(new CreditCardMaskingStrategy());
            _strategies.Add(new SSNMaskingStrategy());
        }

        public void RegisterStrategy(IMaskingStrategy strategy)
        {
            _strategies.Add(strategy);
        }
        /// <summary>
        /// Mask function
        /// 
        /// <para>Strategies: CPF, CreditCard, Phone, Email, SSN</para>
        /// 
        /// <para>Examples: </para>
        /// <para> for CPF: Mask(data, "CPF", MaskingLevel.Full);</para>
        /// <para> for Social Security Number: Mask(data, "SSN", MaskingLevel.Full);</para>
        /// 
        /// </summary>
        public string Mask(string value, string strategyName, MaskingLevel level)
        {
            var strategy = _strategies.FirstOrDefault(s => s.CanHandle(strategyName));
            return strategy?.Mask(value, level) ?? value;
        }
    }
}
