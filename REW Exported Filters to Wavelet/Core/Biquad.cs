using System.Numerics;
using REW_Exported_Filters_to_Wavelet.Exceptions;

namespace REW_Exported_Filters_to_Wavelet.Core;

public class Biquad
{
    public double A0, A1, A2;
    public double B0, B1, B2;

    public static Biquad FromRew(EqFilter f, double fs)
    {
        return f.Type switch
        {
            "PK" => Peaking(f, fs),
            "LS" => LowShelf(f, fs),
            "HS" => HighShelf(f, fs),
            _ => throw new UnsupportedFilterTypeException(f.Type)
        };
    }

    private static Biquad Peaking(EqFilter f, double fs)
    {
        if (f.Gain is null)
            throw new FilterGainRequiredException(f.Type);

        if (f.Q is null)
            throw new FilterQRequiredException(f.Type);

        var gain = f.Gain.Value;
        var q = f.Q.Value;

        if (!double.IsFinite(gain))
            throw new Exception($"Invalid Gain detected: {gain}");

        if (Math.Abs(gain) > 60)
            throw new Exception($"Suspicious Gain: {gain}");

        var a = Math.Pow(10, gain / 40.0);
        var w0 = 2 * Math.PI * f.Fc / fs;
        var cos = Math.Cos(w0);
        var sin = Math.Sin(w0);
        var alpha = sin / (2 * q);

        var b0 = 1 + alpha * a;
        var b1 = -2 * cos;
        var b2 = 1 - alpha * a;

        var a0 = 1 + alpha / a;
        var a1 = -2 * cos;
        var a2 = 1 - alpha / a;

        return Normalize(b0, b1, b2, a0, a1, a2);
    }

    private static Biquad LowShelf(EqFilter f, double fs)
    {
        if (f.Gain is null)
            throw new FilterGainRequiredException(f.Type);

        if (f.Q is null)
            throw new FilterQRequiredException(f.Type);

        var gain = f.Gain.Value;
        var q = f.Q.Value;

        var a = Math.Pow(10, gain / 40.0);
        var w0 = 2 * Math.PI * f.Fc / fs;
        var cos = Math.Cos(w0);
        var sin = Math.Sin(w0);
        var sqrtA = Math.Sqrt(a);
        var alpha = sin / (2 * q);

        var b0 = a * (a + 1 - (a - 1) * cos + 2 * sqrtA * alpha);
        var b1 = 2 * a * (a - 1 - (a + 1) * cos);
        var b2 = a * (a + 1 - (a - 1) * cos - 2 * sqrtA * alpha);

        var a0 = a + 1 + (a - 1) * cos + 2 * sqrtA * alpha;
        var a1 = -2 * (a - 1 + (a + 1) * cos);
        var a2 = a + 1 + (a - 1) * cos - 2 * sqrtA * alpha;

        return Normalize(b0, b1, b2, a0, a1, a2);
    }

    private static Biquad HighShelf(EqFilter f, double fs)
    {
        if (f.Gain is null)
            throw new FilterGainRequiredException(f.Type);

        if (f.Q is null)
            throw new FilterQRequiredException(f.Type);

        var gain = f.Gain.Value;
        var q = f.Q.Value;

        if (!double.IsFinite(gain))
            throw new Exception($"Invalid Gain detected: {gain}");

        if (Math.Abs(gain) > 60)
            throw new Exception($"Suspicious Gain: {gain}");

        var a = Math.Pow(10, gain / 40.0);
        var w0 = 2 * Math.PI * f.Fc / fs;
        var cos = Math.Cos(w0);
        var sin = Math.Sin(w0);
        var sqrtA = Math.Sqrt(a);
        var alpha = sin / (2 * q);

        var b0 = a * (a + 1 + (a - 1) * cos + 2 * sqrtA * alpha);
        var b1 = -2 * a * (a - 1 + (a + 1) * cos);
        var b2 = a * (a + 1 + (a - 1) * cos - 2 * sqrtA * alpha);

        var a0 = a + 1 - (a - 1) * cos + 2 * sqrtA * alpha;
        var a1 = 2 * (a - 1 - (a + 1) * cos);
        var a2 = a + 1 - (a - 1) * cos - 2 * sqrtA * alpha;

        return Normalize(b0, b1, b2, a0, a1, a2);
    }

    private static Biquad Normalize(double b0, double b1, double b2,
        double a0, double a1, double a2)
    {
        if (!double.IsFinite(b0) || !double.IsFinite(a0))
            throw new Exception("COEFFICIENT BREAK");

        if (Math.Abs(a0) < 1e-20)
            throw new Exception("Invalid biquad: a0 is zero");

        var invA0 = 1.0 / a0;

        return new Biquad
        {
            B0 = b0 * invA0,
            B1 = b1 * invA0,
            B2 = b2 * invA0,
            A0 = 1,
            A1 = a1 * invA0,
            A2 = a2 * invA0
        };
    }

    public Complex Evaluate(double frequency, double fs)
    {
        var w = 2 * Math.PI * frequency / fs;

        var z1 = Complex.Exp(new Complex(0, -w));
        var z2 = Complex.Exp(new Complex(0, -2 * w));

        var num =
            B0 +
            B1 * z1 +
            B2 * z2;

        var den =
            1 +
            A1 * z1 +
            A2 * z2;

        return num / den;
    }
}