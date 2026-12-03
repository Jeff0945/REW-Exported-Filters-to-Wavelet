using System.Globalization;

namespace REW_Exported_Filters_to_Wavelet.Core;

public static class WaveletProfileGenerator
{
    public static void Generate(
        string inputPath,
        string outputPath,
        double sampleRate)
    {
        var filters = RewParser.Parse(inputPath);
        var engine = new EqEngine(filters, sampleRate);

        var frequencies = WaveletProcessingModel.Frequencies;

        // Reproduce the gains that Wavelet would initially parse
        // from the existing converter's one-decimal output.
        var importedGains = new float[frequencies.Count];

        for (var i = 0; i < frequencies.Count; i++)
        {
            var response = engine.GetResponseDb(frequencies[i]);

            var formatted = response.ToString(
                "F1",
                CultureInfo.InvariantCulture);

            importedGains[i] = float.Parse(
                formatted,
                NumberStyles.Float,
                CultureInfo.InvariantCulture);
        }

        var normalizationOffset =
            WaveletProcessingModel.GetImportNormalizationOffset(
                importedGains);

        var optimizedGains = WaveletProfileOptimizer.Optimize(
            engine,
            normalizationOffset);

        WriteProfile(outputPath, optimizedGains);
    }

    private static void WriteProfile(
        string outputPath,
        IReadOnlyList<double> gains)
    {
        if (gains.Count != WaveletProcessingModel.Frequencies.Count)
            throw new ArgumentException(
                @"The optimized profile must contain exactly 127 gains.",
                nameof(gains));

        var fullPath = Path.GetFullPath(outputPath);
        var directory = Path.GetDirectoryName(fullPath);

        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        using var writer = new StreamWriter(fullPath, false);

        writer.Write("GraphicEQ: ");

        for (var i = 0; i < gains.Count; i++)
        {
            var frequency = WaveletProcessingModel.Frequencies[i]
                .ToString(CultureInfo.InvariantCulture);

            var gain = gains[i].ToString(
                "F4",
                CultureInfo.InvariantCulture);

            writer.Write($"{frequency} {gain}");

            if (i < gains.Count - 1)
                writer.Write("; ");
        }
    }
}