namespace Methods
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
            label1 = new Label();
            label2 = new Label();
            txtNum1 = new TextBox();
            txtNum2 = new TextBox();
            btnCalculateSum = new Button();
            lblSum = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(70, 44);
            label1.Name = "label1";
            label1.Size = new Size(137, 28);
            label1.TabIndex = 0;
            label1.Text = "Int Number 1: ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(70, 83);
            label2.Name = "label2";
            label2.Size = new Size(137, 28);
            label2.TabIndex = 0;
            label2.Text = "Int Number 2: ";
            // 
            // txtNum1
            // 
            txtNum1.Location = new Point(207, 44);
            txtNum1.Name = "txtNum1";
            txtNum1.Size = new Size(278, 31);
            txtNum1.TabIndex = 1;
            txtNum1.TextChanged += textBox1_TextChanged;
            // 
            // txtNum2
            // 
            txtNum2.Location = new Point(207, 83);
            txtNum2.Name = "txtNum2";
            txtNum2.Size = new Size(278, 31);
            txtNum2.TabIndex = 1;
            // 
            // btnCalculateSum
            // 
            btnCalculateSum.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCalculateSum.Location = new Point(207, 173);
            btnCalculateSum.Name = "btnCalculateSum";
            btnCalculateSum.Size = new Size(266, 61);
            btnCalculateSum.TabIndex = 2;
            btnCalculateSum.Text = "Calculate Sum";
            btnCalculateSum.UseVisualStyleBackColor = true;
            btnCalculateSum.Click += btnCalculateSum_Click;
            // 
            // lblSum
            // 
            lblSum.AutoSize = true;
            lblSum.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSum.Location = new Point(217, 304);
            lblSum.Name = "lblSum";
            lblSum.Size = new Size(246, 32);
            lblSum.TabIndex = 3;
            lblSum.Text = "Sum of Numbers is: ";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(lblSum);
            Controls.Add(btnCalculateSum);
            Controls.Add(txtNum2);
            Controls.Add(txtNum1);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtNum1;
        private TextBox txtNum2;
        private Button btnCalculateSum;
        private Label lblSum;
    }
}
