namespace StringManipulationTool
{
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblInput = new Label();
            txtInput = new TextBox();
            lblOperation = new Label();
            cmbOperations = new ComboBox();
            btnExecute = new Button();
            rtbOutput = new RichTextBox();
            lblStatus = new Label();
            lblOutputHeading = new Label();
            SuspendLayout();
            // 
            // lblInput
            // 
            lblInput.AutoSize = true;
            lblInput.Location = new Point(38, 22);
            lblInput.Name = "lblInput";
            lblInput.Size = new Size(158, 25);
            lblInput.TabIndex = 0;
            lblInput.Text = "Enter Custom Text:";
            // 
            // txtInput
            // 
            txtInput.Location = new Point(38, 60);
            txtInput.Name = "txtInput";
            txtInput.Size = new Size(341, 31);
            txtInput.TabIndex = 1;
            txtInput.Text = "Hello .NET Core 8 Students!";
            // 
            // lblOperation
            // 
            lblOperation.AutoSize = true;
            lblOperation.Location = new Point(38, 113);
            lblOperation.Name = "lblOperation";
            lblOperation.Size = new Size(198, 25);
            lblOperation.TabIndex = 2;
            lblOperation.Text = "Select String Operation:";
            // 
            // cmbOperations
            // 
            cmbOperations.FormattingEnabled = true;
            cmbOperations.Items.AddRange(new object[] { "1. Basic Declaration", "2. Concatenation", "3. Interpolation", "4. Length & Empty Check", "5. Comparison", "6. Case Conversion", "7. Substring", "8. Searching", "9. Splitting", "10. Replacing", "11. Trimming", "12. StringBuilder", "13. Formatting", "14. Verbatim Strings", "15. Raw String Literals" });
            cmbOperations.Location = new Point(38, 152);
            cmbOperations.Name = "cmbOperations";
            cmbOperations.Size = new Size(182, 33);
            cmbOperations.TabIndex = 3;
            // 
            // btnExecute
            // 
            btnExecute.Location = new Point(267, 152);
            btnExecute.Name = "btnExecute";
            btnExecute.Size = new Size(112, 34);
            btnExecute.TabIndex = 4;
            btnExecute.Text = "Execute Operation";
            btnExecute.UseVisualStyleBackColor = true;
            btnExecute.Click += btnExecute_Click;
            // 
            // rtbOutput
            // 
            rtbOutput.Font = new Font("Consolas", 10F);
            rtbOutput.Location = new Point(38, 238);
            rtbOutput.Name = "rtbOutput";
            rtbOutput.ReadOnly = true;
            rtbOutput.Size = new Size(341, 144);
            rtbOutput.TabIndex = 5;
            rtbOutput.Text = "";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(38, 397);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(117, 25);
            lblStatus.TabIndex = 6;
            lblStatus.Text = "Status: Ready";
            // 
            // lblOutputHeading
            // 
            lblOutputHeading.AutoSize = true;
            lblOutputHeading.Location = new Point(38, 200);
            lblOutputHeading.Name = "lblOutputHeading";
            lblOutputHeading.Size = new Size(270, 25);
            lblOutputHeading.TabIndex = 7;
            lblOutputHeading.Text = "Formatted Output & Explanations:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(513, 450);
            Controls.Add(lblOutputHeading);
            Controls.Add(lblStatus);
            Controls.Add(rtbOutput);
            Controls.Add(btnExecute);
            Controls.Add(cmbOperations);
            Controls.Add(lblOperation);
            Controls.Add(txtInput);
            Controls.Add(lblInput);
            Name = "Form1";
            Text = "String Manipulation Tool (.NET 8)";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblInput;
        private TextBox txtInput;
        private Label lblOperation;
        private ComboBox cmbOperations;
        private Button btnExecute;
        private RichTextBox rtbOutput;
        private Label lblStatus;
        private Label lblOutputHeading;
    }
}
