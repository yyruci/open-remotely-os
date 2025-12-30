namespace RemotelyOS.Client
{
    partial class ProgressWindow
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
            progressBar1 = new ProgressBar();
            label1 = new Label();
            messageBox = new Label();
            SuspendLayout();
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(53, 92);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(316, 19);
            progressBar1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 94);
            label1.Name = "label1";
            label1.Size = new Size(35, 17);
            label1.TabIndex = 1;
            label1.Text = "进度:";
            // 
            // messageBox
            // 
            messageBox.AutoSize = true;
            messageBox.Location = new Point(12, 55);
            messageBox.Name = "messageBox";
            messageBox.Size = new Size(35, 17);
            messageBox.TabIndex = 2;
            messageBox.Text = "进度:";
            // 
            // ProgressWindow
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(401, 140);
            Controls.Add(messageBox);
            Controls.Add(label1);
            Controls.Add(progressBar1);
            Name = "ProgressWindow";
            StartPosition = FormStartPosition.CenterParent;
            Text = "ProgressWindow";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ProgressBar progressBar1;
        private Label label1;
        private Label messageBox;
    }
}