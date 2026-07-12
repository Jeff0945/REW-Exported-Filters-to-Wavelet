namespace REW_Exported_Filters_to_Wavelet.Core;

public class EqFilter(string type, double fc, double? gain, double? q)
{
    public string Type { get; } = type;
    public double Fc { get; } = fc;
    public double? Gain { get; } = gain;
    public double? Q { get; } = q;

    public override string ToString()
    {
        return $"Type: {Type} \tFc: {Fc} \tGain: {Gain} \tQ: {Q}";
    }
}