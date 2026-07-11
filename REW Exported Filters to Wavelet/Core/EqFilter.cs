namespace REW_Exported_Filters_to_Wavelet.Core;

public class EqFilter
{
    public string Type { get; }
    public double Fc { get; }
    public double Gain { get; }
    public double Q { get; }

    public EqFilter(string type, double fc, double gain, double q)
    {
        Type = type;
        Fc = fc;
        Gain = gain;
        Q = q;
    }

    public override string ToString()
    {
        return $"Type: {Type} \tFc: {Fc} \tGain: {Gain} \tQ: {Q}";
    }
}