using DPQ.lib.Enums;

namespace DPQ.lib.Interface
{
    /// <summary>
    /// MaskingStrategy
    /// </summary>
    public interface IMaskingStrategy
    {
        string Mask(string value, EMaskingLevel level);
        bool CanHandle(EPII strategyName);
    }
}
