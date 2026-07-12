namespace REW_Exported_Filters_to_Wavelet;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        browseInputFileButton = new System.Windows.Forms.Button();
        inputFilePathInput = new System.Windows.Forms.TextBox();
        label1 = new System.Windows.Forms.Label();
        inputFileDialog = new System.Windows.Forms.OpenFileDialog();
        outputFileDialog = new System.Windows.Forms.SaveFileDialog();
        sampleRate1 = new System.Windows.Forms.RadioButton();
        sampleRate2 = new System.Windows.Forms.RadioButton();
        label2 = new System.Windows.Forms.Label();
        label3 = new System.Windows.Forms.Label();
        outputFilePathInput = new System.Windows.Forms.TextBox();
        browseOutputFileButton = new System.Windows.Forms.Button();
        convertButton = new System.Windows.Forms.Button();
        backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
        SuspendLayout();
        // 
        // browseInputFileButton
        // 
        browseInputFileButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        browseInputFileButton.Location = new System.Drawing.Point(366, 29);
        browseInputFileButton.Name = "browseInputFileButton";
        browseInputFileButton.Size = new System.Drawing.Size(55, 27);
        browseInputFileButton.TabIndex = 0;
        browseInputFileButton.Text = "Browse";
        browseInputFileButton.UseVisualStyleBackColor = true;
        browseInputFileButton.Click += browseInputFileButton_Click;
        // 
        // inputFilePathInput
        // 
        inputFilePathInput.Location = new System.Drawing.Point(12, 31);
        inputFilePathInput.Name = "inputFilePathInput";
        inputFilePathInput.Size = new System.Drawing.Size(348, 23);
        inputFilePathInput.TabIndex = 1;
        inputFilePathInput.TextChanged += inputOutputFilePathInput_TextChanged;
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Font = new System.Drawing.Font("Segoe UI", 10F);
        label1.Location = new System.Drawing.Point(12, 9);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(237, 19);
        label1.TabIndex = 2;
        label1.Text = "Select exported filter settings file (.txt)";
        // 
        // inputFileDialog
        // 
        inputFileDialog.DefaultExt = "txt";
        inputFileDialog.Filter = "Text files (*.txt)|*.txt";
        inputFileDialog.RestoreDirectory = true;
        // 
        // outputFileDialog
        // 
        outputFileDialog.DefaultExt = "txt";
        outputFileDialog.Filter = "Text files (*.txt)|*.txt";
        outputFileDialog.RestoreDirectory = true;
        // 
        // sampleRate1
        // 
        sampleRate1.AutoSize = true;
        sampleRate1.Location = new System.Drawing.Point(12, 88);
        sampleRate1.Name = "sampleRate1";
        sampleRate1.Size = new System.Drawing.Size(72, 19);
        sampleRate1.TabIndex = 3;
        sampleRate1.Text = "44100 Hz";
        sampleRate1.UseVisualStyleBackColor = true;
        // 
        // sampleRate2
        // 
        sampleRate2.AutoSize = true;
        sampleRate2.Checked = true;
        sampleRate2.Location = new System.Drawing.Point(12, 113);
        sampleRate2.Name = "sampleRate2";
        sampleRate2.Size = new System.Drawing.Size(72, 19);
        sampleRate2.TabIndex = 4;
        sampleRate2.TabStop = true;
        sampleRate2.Text = "48000 Hz";
        sampleRate2.UseVisualStyleBackColor = true;
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Font = new System.Drawing.Font("Segoe UI", 10F);
        label2.Location = new System.Drawing.Point(12, 63);
        label2.Margin = new System.Windows.Forms.Padding(3, 6, 3, 3);
        label2.Name = "label2";
        label2.Size = new System.Drawing.Size(81, 19);
        label2.TabIndex = 5;
        label2.Text = "Sample rate";
        // 
        // label3
        // 
        label3.AutoSize = true;
        label3.Font = new System.Drawing.Font("Segoe UI", 10F);
        label3.Location = new System.Drawing.Point(12, 141);
        label3.Margin = new System.Windows.Forms.Padding(3, 6, 3, 0);
        label3.Name = "label3";
        label3.Size = new System.Drawing.Size(107, 19);
        label3.TabIndex = 8;
        label3.Text = "Output file path";
        // 
        // outputFilePathInput
        // 
        outputFilePathInput.Location = new System.Drawing.Point(12, 163);
        outputFilePathInput.Name = "outputFilePathInput";
        outputFilePathInput.Size = new System.Drawing.Size(348, 23);
        outputFilePathInput.TabIndex = 7;
        outputFilePathInput.TextChanged += inputOutputFilePathInput_TextChanged;
        // 
        // browseOutputFileButton
        // 
        browseOutputFileButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
        browseOutputFileButton.Location = new System.Drawing.Point(366, 161);
        browseOutputFileButton.Name = "browseOutputFileButton";
        browseOutputFileButton.Size = new System.Drawing.Size(55, 27);
        browseOutputFileButton.TabIndex = 6;
        browseOutputFileButton.Text = "Browse";
        browseOutputFileButton.UseVisualStyleBackColor = true;
        browseOutputFileButton.Click += browseOutputFileButton_Click;
        // 
        // convertButton
        // 
        convertButton.Enabled = false;
        convertButton.Location = new System.Drawing.Point(12, 192);
        convertButton.Name = "convertButton";
        convertButton.Size = new System.Drawing.Size(409, 75);
        convertButton.TabIndex = 9;
        convertButton.Text = "Convert";
        convertButton.UseVisualStyleBackColor = true;
        convertButton.Click += convertButton_Click;
        // 
        // backgroundWorker1
        // 
        backgroundWorker1.DoWork += backgroundWorker1_DoWork;
        backgroundWorker1.RunWorkerCompleted += backgroundWorker1_RunWorkerCompleted;
        // 
        // Form1
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.SystemColors.Control;
        ClientSize = new System.Drawing.Size(433, 279);
        Controls.Add(convertButton);
        Controls.Add(label3);
        Controls.Add(outputFilePathInput);
        Controls.Add(browseOutputFileButton);
        Controls.Add(label2);
        Controls.Add(sampleRate2);
        Controls.Add(sampleRate1);
        Controls.Add(label1);
        Controls.Add(inputFilePathInput);
        Controls.Add(browseInputFileButton);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        Text = "REW Exported Filters to Wavelet";
        ResumeLayout(false);
        PerformLayout();
    }

    private System.ComponentModel.BackgroundWorker backgroundWorker1;

    private System.Windows.Forms.Button convertButton;

    private System.Windows.Forms.TextBox outputFilePathInput;
    private System.Windows.Forms.Button browseOutputFileButton;
    private System.Windows.Forms.Label label3;

    private System.Windows.Forms.Label label2;

    private System.Windows.Forms.RadioButton sampleRate2;

    private System.Windows.Forms.RadioButton sampleRate1;

    private System.Windows.Forms.SaveFileDialog outputFileDialog;

    private System.Windows.Forms.OpenFileDialog inputFileDialog;

    private System.Windows.Forms.Label label1;

    private System.Windows.Forms.TextBox inputFilePathInput;

    private System.Windows.Forms.Button browseInputFileButton;

    #endregion
}