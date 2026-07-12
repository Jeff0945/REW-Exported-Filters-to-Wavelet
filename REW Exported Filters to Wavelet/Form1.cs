using System.ComponentModel;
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
        if (inputFileDialog.ShowDialog() != DialogResult.OK) return;

        var fullFilePath = inputFileDialog.FileName;

        inputFilePathInput.Text = fullFilePath;

        if (IsOutputPathInputChanged()) return;

        var outputTxtFileName = Path.GetFileNameWithoutExtension(fullFilePath) + ".txt";

        outputFileDialog.FileName = outputTxtFileName;
        outputFilePathInput.Text = Path.Combine(Environment.CurrentDirectory, outputTxtFileName);
    }

    private void browseOutputFileButton_Click(object sender, EventArgs e)
    {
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
        }
        catch (Exception exception)
            when (exception is UnsupportedFilterTypeException
                      or FilterQRequiredException
                      or FilterGainRequiredException)
        {
            MessageBox.Show(exception.Message, @"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void backgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
    {
        convertButton.Enabled = true;
        convertButton.Text = @"Convert";
    }

    private void convertButton_Click(object sender, EventArgs e)
    {
        var sampleRateRadio = Controls.OfType<RadioButton>().FirstOrDefault(r => r.Checked);

        if (sampleRateRadio == null) throw new Exception("No sample rate selected.");

        var inputFilePath = inputFilePathInput.Text;
        var outputFilePath = outputFilePathInput.Text;
        var sampleRate = Convert.ToDouble(sampleRateRadio.Text.Replace(" Hz", ""));

        var inputArgs = Tuple.Create(inputFilePath, outputFilePath, sampleRate);

        backgroundWorker1.RunWorkerAsync(inputArgs);

        convertButton.Enabled = false;
        convertButton.Text = @"Converting...";
    }
}