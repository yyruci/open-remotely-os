namespace RemotelyOS.Client.RemoteAudio
{
    partial class RemoteAudioWindow
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
            localCheckBox = new CheckBox();
            remoteCheckBox = new CheckBox();
            remotePlays = new ComboBox();
            label2 = new Label();
            label3 = new Label();
            remoteCaps = new ComboBox();
            localSpectrumAnalyzer = new SpectrumAnalyzer();
            remoteSpectrumAnalyzer = new SpectrumAnalyzer();
            SuspendLayout();
            // 
            // localCheckBox
            // 
            localCheckBox.AutoSize = true;
            localCheckBox.Location = new Point(18, 68);
            localCheckBox.Name = "localCheckBox";
            localCheckBox.Size = new Size(75, 21);
            localCheckBox.TabIndex = 2;
            localCheckBox.Text = "本地说话";
            localCheckBox.UseVisualStyleBackColor = true;
            localCheckBox.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // remoteCheckBox
            // 
            remoteCheckBox.AutoSize = true;
            remoteCheckBox.Location = new Point(18, 179);
            remoteCheckBox.Name = "remoteCheckBox";
            remoteCheckBox.Size = new Size(75, 21);
            remoteCheckBox.TabIndex = 4;
            remoteCheckBox.Text = "远程声音";
            remoteCheckBox.UseVisualStyleBackColor = true;
            remoteCheckBox.CheckedChanged += checkBox2_CheckedChanged;
            // 
            // remotePlays
            // 
            remotePlays.FormattingEnabled = true;
            remotePlays.Location = new Point(95, 27);
            remotePlays.Name = "remotePlays";
            remotePlays.Size = new Size(391, 25);
            remotePlays.TabIndex = 6;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(18, 30);
            label2.Name = "label2";
            label2.Size = new Size(71, 17);
            label2.TabIndex = 7;
            label2.Text = "远程扬声器:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(18, 137);
            label3.Name = "label3";
            label3.Size = new Size(71, 17);
            label3.TabIndex = 9;
            label3.Text = "远程麦克风:";
            // 
            // remoteCaps
            // 
            remoteCaps.FormattingEnabled = true;
            remoteCaps.Location = new Point(95, 134);
            remoteCaps.Name = "remoteCaps";
            remoteCaps.Size = new Size(391, 25);
            remoteCaps.TabIndex = 8;
            // 
            // localSpectrumAnalyzer
            // 
            localSpectrumAnalyzer.BackColor = Color.FromArgb(32, 32, 32);
            localSpectrumAnalyzer.BackgroundColor = Color.FromArgb(32, 32, 32);
            localSpectrumAnalyzer.CenterLineColor = Color.FromArgb(100, 100, 100);
            localSpectrumAnalyzer.GridColor = Color.FromArgb(64, 64, 64);
            localSpectrumAnalyzer.LineWidth = 2;
            localSpectrumAnalyzer.Location = new Point(95, 56);
            localSpectrumAnalyzer.Name = "localSpectrumAnalyzer";
            localSpectrumAnalyzer.ShowGrid = true;
            localSpectrumAnalyzer.Size = new Size(391, 44);
            localSpectrumAnalyzer.TabIndex = 10;
            localSpectrumAnalyzer.Text = "spectrumAnalyzer1";
            localSpectrumAnalyzer.WaveColor = Color.FromArgb(0, 120, 215);
            // 
            // remoteSpectrumAnalyzer
            // 
            remoteSpectrumAnalyzer.BackColor = Color.FromArgb(32, 32, 32);
            remoteSpectrumAnalyzer.BackgroundColor = Color.FromArgb(32, 32, 32);
            remoteSpectrumAnalyzer.CenterLineColor = Color.FromArgb(100, 100, 100);
            remoteSpectrumAnalyzer.GridColor = Color.FromArgb(64, 64, 64);
            remoteSpectrumAnalyzer.LineWidth = 2;
            remoteSpectrumAnalyzer.Location = new Point(95, 163);
            remoteSpectrumAnalyzer.Name = "remoteSpectrumAnalyzer";
            remoteSpectrumAnalyzer.ShowGrid = true;
            remoteSpectrumAnalyzer.Size = new Size(391, 51);
            remoteSpectrumAnalyzer.TabIndex = 11;
            remoteSpectrumAnalyzer.Text = "spectrumAnalyzer2";
            remoteSpectrumAnalyzer.WaveColor = Color.Lime;
            // 
            // RemoteAudioWindow
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(512, 242);
            Controls.Add(remoteSpectrumAnalyzer);
            Controls.Add(localSpectrumAnalyzer);
            Controls.Add(label3);
            Controls.Add(remoteCaps);
            Controls.Add(label2);
            Controls.Add(remotePlays);
            Controls.Add(remoteCheckBox);
            Controls.Add(localCheckBox);
            Name = "RemoteAudioWindow";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "远程语音 - 带波形显示";
            FormClosing += RemoteAudio_FormClosing;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox localCheckBox;
        private CheckBox remoteCheckBox;
        private ComboBox remotePlays;
        private Label label2;
        private Label label3;
        private ComboBox remoteCaps;
        private SpectrumAnalyzer localSpectrumAnalyzer;
        private SpectrumAnalyzer remoteSpectrumAnalyzer;
    }
}