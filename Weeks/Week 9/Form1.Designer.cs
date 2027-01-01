namespace Result_Calculator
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
            lblname = new Label();
            txtStudentName = new TextBox();
            label2 = new Label();
            txtProgramming = new TextBox();
            label3 = new Label();
            txtDatabase = new TextBox();
            label4 = new Label();
            txtNetworking = new TextBox();
            btnCalculate = new Button();
            panel1 = new Panel();
            lblStatus = new Label();
            lblGrade = new Label();
            lblAverage = new Label();
            lblTotal = new Label();
            lbl4 = new Label();
            lbl2 = new Label();
            lbl3 = new Label();
            lbl1 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.Highlight;
            label1.Location = new Point(255, 9);
            label1.Name = "label1";
            label1.Size = new Size(396, 38);
            label1.TabIndex = 0;
            label1.Text = "STUDENT RESULT CALCULATOR ";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblname
            // 
            lblname.AutoSize = true;
            lblname.Location = new Point(60, 65);
            lblname.Name = "lblname";
            lblname.Size = new Size(139, 25);
            lblname.TabIndex = 1;
            lblname.Text = "Student Name : ";
            // 
            // txtStudentName
            // 
            txtStudentName.Location = new Point(255, 65);
            txtStudentName.Name = "txtStudentName";
            txtStudentName.Size = new Size(382, 31);
            txtStudentName.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(60, 102);
            label2.Name = "label2";
            label2.Size = new Size(189, 25);
            label2.TabIndex = 1;
            label2.Text = "Programming Marks : ";
            // 
            // txtProgramming
            // 
            txtProgramming.Location = new Point(255, 102);
            txtProgramming.Name = "txtProgramming";
            txtProgramming.Size = new Size(382, 31);
            txtProgramming.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(60, 150);
            label3.Name = "label3";
            label3.Size = new Size(148, 25);
            label3.TabIndex = 1;
            label3.Text = "Database Marks :";
            // 
            // txtDatabase
            // 
            txtDatabase.Location = new Point(255, 150);
            txtDatabase.Name = "txtDatabase";
            txtDatabase.Size = new Size(382, 31);
            txtDatabase.TabIndex = 2;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(60, 187);
            label4.Name = "label4";
            label4.Size = new Size(157, 25);
            label4.TabIndex = 1;
            label4.Text = "Networking Marks";
            // 
            // txtNetworking
            // 
            txtNetworking.Location = new Point(255, 187);
            txtNetworking.Name = "txtNetworking";
            txtNetworking.Size = new Size(382, 31);
            txtNetworking.TabIndex = 2;
            // 
            // btnCalculate
            // 
            btnCalculate.BackColor = SystemColors.ActiveCaption;
            btnCalculate.Location = new Point(316, 244);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(273, 64);
            btnCalculate.TabIndex = 4;
            btnCalculate.Text = "Calculate Result";
            btnCalculate.UseVisualStyleBackColor = false;
            btnCalculate.Click += btnCalculate_Click;
            btnCalculate.MouseClick += btnCalculate_MouseClick;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Aquamarine;
            panel1.Controls.Add(lblStatus);
            panel1.Controls.Add(lblGrade);
            panel1.Controls.Add(lblAverage);
            panel1.Controls.Add(lblTotal);
            panel1.Controls.Add(lbl4);
            panel1.Controls.Add(lbl2);
            panel1.Controls.Add(lbl3);
            panel1.Controls.Add(lbl1);
            panel1.Location = new Point(12, 372);
            panel1.Name = "panel1";
            panel1.Size = new Size(921, 218);
            panel1.TabIndex = 5;
            // 
            // lblStatus
            // 
            lblStatus.BackColor = Color.White;
            lblStatus.ForeColor = SystemColors.ButtonHighlight;
            lblStatus.Location = new Point(236, 160);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(341, 37);
            lblStatus.TabIndex = 6;
            // 
            // lblGrade
            // 
            lblGrade.BackColor = Color.White;
            lblGrade.ForeColor = SystemColors.ButtonHighlight;
            lblGrade.Location = new Point(236, 110);
            lblGrade.Name = "lblGrade";
            lblGrade.Size = new Size(341, 37);
            lblGrade.TabIndex = 6;
            // 
            // lblAverage
            // 
            lblAverage.BackColor = Color.White;
            lblAverage.ForeColor = SystemColors.ButtonHighlight;
            lblAverage.Location = new Point(236, 59);
            lblAverage.Name = "lblAverage";
            lblAverage.Size = new Size(341, 37);
            lblAverage.TabIndex = 6;
            // 
            // lblTotal
            // 
            lblTotal.BackColor = Color.White;
            lblTotal.ForeColor = SystemColors.ButtonHighlight;
            lblTotal.Location = new Point(236, 12);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(341, 37);
            lblTotal.TabIndex = 6;
            // 
            // lbl4
            // 
            lbl4.AutoSize = true;
            lbl4.Location = new Point(24, 160);
            lbl4.Name = "lbl4";
            lbl4.Size = new Size(121, 25);
            lbl4.TabIndex = 3;
            lbl4.Text = "Result Status: ";
            // 
            // lbl2
            // 
            lbl2.AutoSize = true;
            lbl2.Location = new Point(24, 59);
            lbl2.Name = "lbl2";
            lbl2.Size = new Size(130, 25);
            lbl2.TabIndex = 4;
            lbl2.Text = "Average Marks";
            // 
            // lbl3
            // 
            lbl3.AutoSize = true;
            lbl3.Location = new Point(24, 110);
            lbl3.Name = "lbl3";
            lbl3.Size = new Size(68, 25);
            lbl3.TabIndex = 5;
            lbl3.Text = "Grade: ";
            // 
            // lbl1
            // 
            lbl1.AutoSize = true;
            lbl1.Location = new Point(24, 12);
            lbl1.Name = "lbl1";
            lbl1.Size = new Size(116, 25);
            lbl1.TabIndex = 6;
            lbl1.Text = "Total Marks : ";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(965, 617);
            Controls.Add(panel1);
            Controls.Add(btnCalculate);
            Controls.Add(txtNetworking);
            Controls.Add(label4);
            Controls.Add(txtProgramming);
            Controls.Add(txtDatabase);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(txtStudentName);
            Controls.Add(lblname);
            Controls.Add(label1);
            Name = "Form1";
            Text = "m";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblname;
        private TextBox txtStudentName;
        private Label label2;
        private TextBox txtProgramming;
        private Label label3;
        private TextBox txtDatabase;
        private Label label4;
        private TextBox txtNetworking;
        private Button btnCalculate;
        private Panel panel1;
        private TextBox txtStatus;
        private Label lbl4;
        private Label lbl2;
        private Label lbl3;
        private Label lbl1;
        private Label lblTotal;
        private Label lblStatus;
        private Label lblGrade;
        private Label lblAverage;
    }
}
