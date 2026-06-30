using System.Numerics;

namespace REW_Filters_to_Measurement_Prototype;

public class EqEngine
{
    private readonly List<Biquad> _filters;
    private readonly double _sampleRate;

    public EqEngine(List<EqFilter> filters, double sampleRate)
    {
        _sampleRate = sampleRate;
        _filters = [];

        foreach (var f in filters)
        {
            _filters.Add(Biquad.FromRew(f, sampleRate));
        }
    }

    public double GetResponseDb(double frequency)
    {
        var h = Complex.One;

        foreach (var f in _filters)
        {
            h *= f.Evaluate(frequency, _sampleRate);
        }

        return 20.0 * Math.Log10(h.Magnitude + 1e-12);
    }
}