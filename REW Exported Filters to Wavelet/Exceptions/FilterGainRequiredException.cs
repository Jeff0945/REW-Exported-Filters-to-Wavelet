namespace REW_Exported_Filters_to_Wavelet.Exceptions;

public class FilterGainRequiredException(string filterType)
    : Exception($"The filter type '{filterType}' requires a gain value.")
{
}