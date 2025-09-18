namespace intersection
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
			txtResult = new TextBox();
			line = new GroupBox();
			txtD = new TextBox();
			label8 = new Label();
			txtY2 = new TextBox();
			label4 = new Label();
			txtX2 = new TextBox();
			label3 = new Label();
			txtY1 = new TextBox();
			label2 = new Label();
			label1 = new Label();
			txtX1 = new TextBox();
			groupBox2 = new GroupBox();
			txtR = new TextBox();
			label7 = new Label();
			txtCY = new TextBox();
			label6 = new Label();
			txtCX = new TextBox();
			label5 = new Label();
			btnCalc = new Button();
			line.SuspendLayout();
			groupBox2.SuspendLayout();
			SuspendLayout();
			// 
			// txtResult
			// 
			txtResult.Location = new Point(409, 12);
			txtResult.Multiline = true;
			txtResult.Name = "txtResult";
			txtResult.Size = new Size(379, 426);
			txtResult.TabIndex = 3;
			// 
			// line
			// 
			line.Controls.Add(txtD);
			line.Controls.Add(label8);
			line.Controls.Add(txtY2);
			line.Controls.Add(label4);
			line.Controls.Add(txtX2);
			line.Controls.Add(label3);
			line.Controls.Add(txtY1);
			line.Controls.Add(label2);
			line.Controls.Add(label1);
			line.Controls.Add(txtX1);
			line.Location = new Point(12, 12);
			line.Name = "line";
			line.Size = new Size(391, 181);
			line.TabIndex = 0;
			line.TabStop = false;
			line.Text = "line";
			// 
			// txtD
			// 
			txtD.Location = new Point(237, 124);
			txtD.Name = "txtD";
			txtD.Size = new Size(125, 27);
			txtD.TabIndex = 9;
			txtD.TextAlign = HorizontalAlignment.Right;
			// 
			// label8
			// 
			label8.AutoSize = true;
			label8.Location = new Point(213, 127);
			label8.Name = "label8";
			label8.Size = new Size(18, 20);
			label8.TabIndex = 8;
			label8.Text = "d";
			// 
			// txtY2
			// 
			txtY2.Location = new Point(237, 76);
			txtY2.Name = "txtY2";
			txtY2.Size = new Size(125, 27);
			txtY2.TabIndex = 7;
			txtY2.TextAlign = HorizontalAlignment.Right;
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.Location = new Point(207, 79);
			label4.Name = "label4";
			label4.Size = new Size(24, 20);
			label4.TabIndex = 6;
			label4.Text = "y2";
			// 
			// txtX2
			// 
			txtX2.Location = new Point(56, 76);
			txtX2.Name = "txtX2";
			txtX2.Size = new Size(125, 27);
			txtX2.TabIndex = 5;
			txtX2.TextAlign = HorizontalAlignment.Right;
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Location = new Point(26, 79);
			label3.Name = "label3";
			label3.Size = new Size(24, 20);
			label3.TabIndex = 4;
			label3.Text = "x2";
			// 
			// txtY1
			// 
			txtY1.Location = new Point(237, 34);
			txtY1.Name = "txtY1";
			txtY1.Size = new Size(125, 27);
			txtY1.TabIndex = 3;
			txtY1.TextAlign = HorizontalAlignment.Right;
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Location = new Point(207, 37);
			label2.Name = "label2";
			label2.Size = new Size(24, 20);
			label2.TabIndex = 2;
			label2.Text = "y1";
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Location = new Point(26, 37);
			label1.Name = "label1";
			label1.Size = new Size(24, 20);
			label1.TabIndex = 0;
			label1.Text = "x1";
			// 
			// txtX1
			// 
			txtX1.Location = new Point(56, 34);
			txtX1.Name = "txtX1";
			txtX1.Size = new Size(125, 27);
			txtX1.TabIndex = 1;
			txtX1.TextAlign = HorizontalAlignment.Right;
			// 
			// groupBox2
			// 
			groupBox2.Controls.Add(txtR);
			groupBox2.Controls.Add(label7);
			groupBox2.Controls.Add(txtCY);
			groupBox2.Controls.Add(label6);
			groupBox2.Controls.Add(txtCX);
			groupBox2.Controls.Add(label5);
			groupBox2.Location = new Point(12, 199);
			groupBox2.Name = "groupBox2";
			groupBox2.Size = new Size(391, 189);
			groupBox2.TabIndex = 1;
			groupBox2.TabStop = false;
			groupBox2.Text = "circle";
			// 
			// txtR
			// 
			txtR.Location = new Point(237, 80);
			txtR.Name = "txtR";
			txtR.Size = new Size(125, 27);
			txtR.TabIndex = 5;
			txtR.TextAlign = HorizontalAlignment.Right;
			// 
			// label7
			// 
			label7.AutoSize = true;
			label7.Location = new Point(217, 83);
			label7.Name = "label7";
			label7.Size = new Size(14, 20);
			label7.TabIndex = 4;
			label7.Text = "r";
			// 
			// txtCY
			// 
			txtCY.Location = new Point(237, 37);
			txtCY.Name = "txtCY";
			txtCY.Size = new Size(125, 27);
			txtCY.TabIndex = 3;
			txtCY.TextAlign = HorizontalAlignment.Right;
			// 
			// label6
			// 
			label6.AutoSize = true;
			label6.Location = new Point(208, 40);
			label6.Name = "label6";
			label6.Size = new Size(23, 20);
			label6.TabIndex = 2;
			label6.Text = "cy";
			// 
			// txtCX
			// 
			txtCX.Location = new Point(55, 34);
			txtCX.Name = "txtCX";
			txtCX.Size = new Size(125, 27);
			txtCX.TabIndex = 1;
			txtCX.TextAlign = HorizontalAlignment.Right;
			// 
			// label5
			// 
			label5.AutoSize = true;
			label5.Location = new Point(26, 37);
			label5.Name = "label5";
			label5.Size = new Size(23, 20);
			label5.TabIndex = 0;
			label5.Text = "cx";
			// 
			// btnCalc
			// 
			btnCalc.Location = new Point(309, 409);
			btnCalc.Name = "btnCalc";
			btnCalc.Size = new Size(94, 29);
			btnCalc.TabIndex = 2;
			btnCalc.Text = "calc";
			btnCalc.UseVisualStyleBackColor = true;
			btnCalc.Click += btnCalc_Click;
			// 
			// Form1
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(800, 450);
			Controls.Add(btnCalc);
			Controls.Add(groupBox2);
			Controls.Add(line);
			Controls.Add(txtResult);
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "Form1";
			Text = "Intersection Calculator";
			line.ResumeLayout(false);
			line.PerformLayout();
			groupBox2.ResumeLayout(false);
			groupBox2.PerformLayout();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private TextBox txtResult;
		private GroupBox line;
		private TextBox textBox3;
		private Label label3;
		private TextBox textBox2;
		private Label label2;
		private Label label1;
		private TextBox txtX1;
		private TextBox txtY2;
		private TextBox txtY1;
		private Label label4;
		private TextBox txtX2;
		private GroupBox groupBox2;
		private TextBox txtCY;
		private Label label6;
		private TextBox txtCX;
		private Label label5;
		private TextBox txtR;
		private Label label7;
		private Button btnCalc;
		private TextBox txtD;
		private Label label8;
	}
}
