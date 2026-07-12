namespace REW_Exported_Filters_to_Wavelet.Exceptions;

public class UnsupportedFilterTypeException(string filterType)
    : Exception($"The filter type '{filterType}' is not supported.")
{
}