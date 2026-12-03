namespace REW_Exported_Filters_to_Wavelet.Core;

internal static class WaveletProcessingModel
{
    // Mirrors the 127-band grid used by Converter.WaveletBands.
    // Keep these values synchronized if Wavelet changes its import format.
    private static readonly int[] FrequencyValues =
    [
        20, 21, 22, 23, 24, 26, 27, 29, 30, 32, 34, 36, 38, 40,
        43, 45, 48, 50, 53, 56, 59, 63, 66, 70, 74, 78, 83, 87,
        92, 97, 103, 109, 115, 121, 128, 136, 143, 151, 160, 169,
        178, 188, 199, 210, 222, 235, 248, 262, 277, 292, 309, 326,
        345, 364, 385, 406, 429, 453, 479, 506, 534, 565, 596, 630,
        665, 703, 743, 784, 829, 875, 924, 977, 1032, 1090, 1151, 1216,
        1284, 1357, 1433, 1514, 1599, 1689, 1784, 1885, 1991, 2103,
        2221, 2347, 2479, 2618, 2766, 2921, 3086, 3260, 3443, 3637,
        3842, 4058, 4287, 4528, 4783, 5052, 5337, 5637, 5955, 6290,
        6644, 7018, 7414, 7831, 8272, 8738, 9230, 9749, 10298, 10878,
        11490, 12137, 12821, 13543, 14305, 15110, 15961, 16860, 17809,
        18812, 19871
    ];

    public static IReadOnlyList<int> Frequencies { get; } =
        Array.AsReadOnly(FrequencyValues);

    public static bool IsNormalizationBand(int index)
    {
        var frequency = FrequencyValues[index];

        return frequency >= 101 && frequency < 10000;
    }

    /// <summary>
    ///     Reproduces Wavelet's import-time gain offset.
    ///     The supplied values must already be Float32 values,
    ///     as Wavelet parses imported gains as Java Float.
    /// </summary>
    public static double GetImportNormalizationOffset(
        IReadOnlyList<float> importedGains)
    {
        ArgumentNullException.ThrowIfNull(importedGains);

        if (importedGains.Count != FrequencyValues.Length)
            throw new ArgumentException(
                @"The profile must contain exactly 127 gains.",
                nameof(importedGains));

        double sum = 0;
        var count = 0;

        for (var i = 0; i < FrequencyValues.Length; i++)
        {
            if (!IsNormalizationBand(i))
                continue;

            sum += importedGains[i];
            count++;
        }

        if (count == 0)
            throw new InvalidOperationException(
                "No Wavelet normalization bands were found.");

        return sum / count;
    }
}