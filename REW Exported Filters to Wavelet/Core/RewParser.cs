using System.Globalization;
using System.Text.RegularExpressions;

namespace REW_Exported_Filters_to_Wavelet.Core;

public partial class RewParser
{
    private static readonly Regex Rx = MyRegex();

    [GeneratedRegex(
        @"^\s*Filter(?:\s+\d+)?\s*:\s*ON\s+(?<type>[A-Za-z]+)\s+Fc\s+(?<fc>[0-9.]+)\s*Hz(?:\s+Gain\s+(?<gain>-?[0-9.]+)\s*dB)?(?:\s+Q\s+(?<q>[0-9.]+))?$",
        RegexOptions.IgnoreCase, "en-PH")]
    private static partial Regex MyRegex();

    public static List<EqFilter> Parse(string inputPath)
    {
        var list = new List<EqFilter>();

        foreach (var line in File.ReadAllLines(inputPath))
        {
            var m = Rx.Match(line);

            if (!m.Success) continue;

            var type = m.Groups["type"].Value.ToUpperInvariant();

            if (type == "NONE" || string.IsNullOrWhiteSpace(type))
                continue;

            if (!double.TryParse(m.Groups["fc"].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var fc))
                continue;

            double? gainToAssign = null;

            if (m.Groups["gain"].Success)
            {
                double.TryParse(m.Groups["gain"].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var gain);

                gainToAssign = gain;
            }

            double? qToAssign = 0.707;

            if (m.Groups["q"].Success)
            {
                double.TryParse(m.Groups["q"].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var q);

                qToAssign = q;
            }

            list.Add(new EqFilter(type, fc, gainToAssign, qToAssign));
        }

        return list;
    }
}