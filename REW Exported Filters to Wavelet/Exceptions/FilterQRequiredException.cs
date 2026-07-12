namespace REW_Exported_Filters_to_Wavelet.Exceptions;

public class FilterQRequiredException(string filterType)
    : Exception($"The filter type '{filterType}' requires a Q value.")
{
}