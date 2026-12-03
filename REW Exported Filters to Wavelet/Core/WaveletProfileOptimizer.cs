namespace REW_Exported_Filters_to_Wavelet.Core;

internal static class WaveletProfileOptimizer
{
    // Simpson's rule requires an even number of intervals.
    private const int IntegrationIntervals = 32;

    public static double[] Optimize(
        EqEngine targetEngine,
        double targetNormalizationOffset)
    {
        ArgumentNullException.ThrowIfNull(targetEngine);

        if (!double.IsFinite(targetNormalizationOffset))
            throw new ArgumentOutOfRangeException(
                nameof(targetNormalizationOffset));

        var frequencies = WaveletProcessingModel.Frequencies;
        var count = frequencies.Count;

        var gains = new double[count];
        var bandWidths = new double[count];

        // First band ends at 20 Hz. The target range also begins
        // at 20 Hz, so use the response at that boundary.
        gains[0] =
            targetEngine.GetResponseDb(frequencies[0])
            - targetNormalizationOffset;

        // Calculate the best constant gain for each remaining band.
        for (var i = 1; i < count; i++)
        {
            var lowerFrequency = frequencies[i - 1];
            var upperFrequency = frequencies[i];

            var logLower = Math.Log(lowerFrequency);
            var logUpper = Math.Log(upperFrequency);

            var logWidth = logUpper - logLower;

            if (!double.IsFinite(logWidth) || logWidth <= 0)
                throw new InvalidOperationException(
                    $"Invalid frequency interval at band {i}.");

            bandWidths[i] = logWidth;

            gains[i] = CalculateBandAverage(
                targetEngine,
                targetNormalizationOffset,
                logLower,
                logUpper);
        }

        ApplyImportNormalizationConstraint(gains, bandWidths);

        foreach (var gain in gains)
            if (!double.IsFinite(gain))
                throw new InvalidOperationException(
                    "The optimizer produced a non-finite gain.");

        return gains;
    }

    private static double CalculateBandAverage(
        EqEngine engine,
        double normalizationOffset,
        double logLower,
        double logUpper)
    {
        var logWidth = logUpper - logLower;
        var step = logWidth / IntegrationIntervals;

        var sum = EvaluateTarget(
            engine,
            normalizationOffset,
            Math.Exp(logLower));

        sum += EvaluateTarget(
            engine,
            normalizationOffset,
            Math.Exp(logUpper));

        for (var i = 1; i < IntegrationIntervals; i++)
        {
            var logFrequency = logLower + i * step;
            var frequency = Math.Exp(logFrequency);

            var coefficient = i % 2 == 0 ? 2.0 : 4.0;

            sum += coefficient * EvaluateTarget(
                engine,
                normalizationOffset,
                frequency);
        }

        // Simpson integration in log-frequency space.
        var integral = step / 3.0 * sum;

        return integral / logWidth;
    }

    private static double EvaluateTarget(
        EqEngine engine,
        double normalizationOffset,
        double frequency)
    {
        return engine.GetResponseDb(frequency)
               - normalizationOffset;
    }

    private static void ApplyImportNormalizationConstraint(
        double[] gains,
        double[] bandWidths)
    {
        double gainSum = 0;
        double inverseWidthSum = 0;

        for (var i = 0; i < gains.Length; i++)
        {
            if (!WaveletProcessingModel.IsNormalizationBand(i))
                continue;

            if (bandWidths[i] <= 0)
                throw new InvalidOperationException(
                    $"Invalid band width at normalization band {i}.");

            gainSum += gains[i];
            inverseWidthSum += 1.0 / bandWidths[i];
        }

        if (inverseWidthSum <= 0)
            throw new InvalidOperationException(
                "Unable to calculate the normalization constraint.");

        // Minimize the weighted squared error subject to:
        //
        // Sum(gain[i]) = 0
        //
        // for Wavelet's selected normalization bands.
        var correction = gainSum / inverseWidthSum;

        for (var i = 0; i < gains.Length; i++)
        {
            if (!WaveletProcessingModel.IsNormalizationBand(i))
                continue;

            gains[i] -= correction / bandWidths[i];
        }
    }
}