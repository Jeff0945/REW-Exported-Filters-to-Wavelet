using System.ComponentModel;
using System.Globalization;
using System.Media;
using REW_Exported_Filters_to_Wavelet.Core;
using REW_Exported_Filters_to_Wavelet.Exceptions;

namespace REW_Exported_Filters_to_Wavelet;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void browseInputFileButton_Click(object sender, EventArgs e)
    {
        inputFileDialog.InitialDirectory = Path.GetDirectoryName(inputFilePathInput.Text.Trim());

        if (inputFileDialog.ShowDialog() != DialogResult.OK) return;

        var fullFilePath = inputFileDialog.FileName;
        var outputTxtFileName = Path.GetFileNameWithoutExtension(fullFilePath) + ".txt";

        inputFilePathInput.Text = fullFilePath;

        outputFileDialog.FileName = outputTxtFileName;

        if (IsOutputPathInputChanged())
        {
            var outputPath = Path.GetDirectoryName(outputFilePathInput.Text);
            outputFilePathInput.Text = Path.Combine(outputPath!, outputTxtFileName);
        }
        else
        {
            var desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);

            outputFilePathInput.Text = Path.Combine(desktopPath, outputTxtFileName);
        }
    }

    private void browseOutputFileButton_Click(object sender, EventArgs e)
    {
        outputFileDialog.InitialDirectory = Path.GetDirectoryName(outputFilePathInput.Text.Trim());

        if (outputFileDialog.ShowDialog() != DialogResult.OK) return;

        outputFilePathInput.Text = outputFileDialog.FileName;
    }

    private bool IsOutputPathInputChanged()
    {
        if (outputFilePathInput.Text == Path.Combine(Environment.CurrentDirectory,
                Path.GetFileNameWithoutExtension(inputFilePathInput.Text) + ".txt"))
            return false;

        return outputFilePathInput.Text.Trim().Length != 0;
    }

    private void inputOutputFilePathInput_TextChanged(object sender, EventArgs e)
    {
        var inputFilePath = inputFilePathInput.Text.Trim();
        var outputFilePath = outputFilePathInput.Text.Trim();

        convertButton.Enabled = inputFilePath.Length != 0 && outputFilePath.Length != 0;
    }

    private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
    {
        var args = (Tuple<string, string, double>)e.Argument!;

        try
        {
            Converter.Convert(args.Item1, args.Item2, args.Item3);

            var waveletAwareOutputPath = BuildWaveletAwareOutputPath(args.Item2);
            
            WaveletProfileGenerator.Generate(
                args.Item1,
                waveletAwareOutputPath,
                args.Item3);
        }
        catch (Exception exception) when (exception is UnsupportedFilterTypeException or FilterGainRequiredException)
        {
            MessageBox.Show(exception.Message, @"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            e.Cancel = true;
        }
    }

    private async void backgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
    {
        if (e.Error is not null)
            MessageBox.Show(
                e.Error.GetBaseException().Message,
                @"Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        else if (!e.Cancelled)
        {
            convertButton.Text = @"Done!";

            SystemSounds.Exclamation.Play();

            await Task.Delay(1500);
        }

        convertButton.Enabled = true;
        convertButton.Text = @"Convert";
    }

    private void convertButton_Click(object sender, EventArgs e)
    {
        var sampleRateRadio = Controls.OfType<RadioButton>().FirstOrDefault(r => r.Checked);

        if (sampleRateRadio == null) throw new Exception("No sample rate selected.");

        var inputFilePath = inputFilePathInput.Text;
        var outputFilePath = outputFilePathInput.Text;
        var sampleRate = Convert.ToDouble(sampleRateRadio.Text.Replace(" Hz", ""), CultureInfo.InvariantCulture);

        var inputArgs = Tuple.Create(inputFilePath, outputFilePath, sampleRate);

        backgroundWorker1.RunWorkerAsync(inputArgs);

        convertButton.Enabled = false;
        convertButton.Text = @"Converting...";
    }

    private static string BuildWaveletAwareOutputPath(string outputPath)
    {
        var fullPath = Path.GetFullPath(outputPath);

        var directory = Path.GetDirectoryName(fullPath)!;
        var fileName = Path.GetFileNameWithoutExtension(fullPath);
        var extension = Path.GetExtension(fullPath);

        if (string.IsNullOrWhiteSpace(extension))
            extension = ".txt";

        return Path.Combine(
            directory,
            $"{fileName}.wavelet-aware{extension}");
    }
}