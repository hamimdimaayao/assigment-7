namespace LabAssignment07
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
            // Create controls
            txtDisplay = new TextBox();
            lblExpression = new Label();

            btnClear = new Button();
            btnBackspace = new Button();
            btnModulo = new Button();
            btnDivide = new Button();

            btn7 = new Button();
            btn8 = new Button();
            btn9 = new Button();
            btnMultiply = new Button();

            btn4 = new Button();
            btn5 = new Button();
            btn6 = new Button();
            btnSubtract = new Button();

            btn1 = new Button();
            btn2 = new Button();
            btn3 = new Button();
            btnAdd = new Button();

            btn0 = new Button();
            btnDecimal = new Button();
            btnEquals = new Button();

            SuspendLayout();

            // Form properties
            this.ClientSize = new Size(400, 600);
            this.MinimumSize = new Size(400, 600);
            this.MaximumSize = new Size(400, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = ColorTranslator.FromHtml("#1E1E2E");
            this.Font = new Font("Segoe UI", 10F);
            this.Name = "Form1";
            this.Text = "Calculator";

            // txtDisplay
            txtDisplay.Name = "txtDisplay";
            txtDisplay.Size = new Size(356, 80);
            txtDisplay.Location = new Point(12, 20);
            txtDisplay.Text = "0";
            txtDisplay.ReadOnly = true;
            txtDisplay.BackColor = ColorTranslator.FromHtml("#2A2A3E");
            txtDisplay.ForeColor = Color.White;
            txtDisplay.BorderStyle = BorderStyle.None;
            txtDisplay.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            txtDisplay.TextAlign = HorizontalAlignment.Right;

            // lblExpression
            lblExpression.Name = "lblExpression";
            lblExpression.Size = new Size(356, 25);
            lblExpression.Location = new Point(12, 108);
            lblExpression.BackColor = ColorTranslator.FromHtml("#1E1E2E");
            lblExpression.ForeColor = ColorTranslator.FromHtml("#888888");
            lblExpression.Font = new Font("Segoe UI", 9F);
            lblExpression.TextAlign = ContentAlignment.MiddleRight;

            // Button helper
            void SetupButton(Button b, string text, Point location, Size size, string backColorHex)
            {
                b.Text = text;
                b.Size = size;
                b.Location = location;
                b.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
                b.ForeColor = Color.White;
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
                b.BackColor = ColorTranslator.FromHtml(backColorHex);
                b.Cursor = Cursors.Hand;
            }

            int startX = 12;
            int startY = 145;
            int btnW = 80;
            int btnH = 60;
            int gap = 5;

            Point pos(int col, int row) => new Point(startX + col * (btnW + gap), startY + row * (btnH + gap));

            // Row 1
            SetupButton(btnClear, "C", pos(0, 0), new Size(btnW, btnH), "#E05555");
            SetupButton(btnBackspace, "⌫", pos(1, 0), new Size(btnW, btnH), "#3A3A5C");
            SetupButton(btnModulo, "%", pos(2, 0), new Size(btnW, btnH), "#3A3A5C");
            SetupButton(btnDivide, "÷", pos(3, 0), new Size(btnW, btnH), "#FF8C00");

            // Row 2
            SetupButton(btn7, "7", pos(0, 1), new Size(btnW, btnH), "#2E2E4E");
            SetupButton(btn8, "8", pos(1, 1), new Size(btnW, btnH), "#2E2E4E");
            SetupButton(btn9, "9", pos(2, 1), new Size(btnW, btnH), "#2E2E4E");
            SetupButton(btnMultiply, "×", pos(3, 1), new Size(btnW, btnH), "#FF8C00");

            // Row 3
            SetupButton(btn4, "4", pos(0, 2), new Size(btnW, btnH), "#2E2E4E");
            SetupButton(btn5, "5", pos(1, 2), new Size(btnW, btnH), "#2E2E4E");
            SetupButton(btn6, "6", pos(2, 2), new Size(btnW, btnH), "#2E2E4E");
            SetupButton(btnSubtract, "−", pos(3, 2), new Size(btnW, btnH), "#FF8C00");

            // Row 4
            SetupButton(btn1, "1", pos(0, 3), new Size(btnW, btnH), "#2E2E4E");
            SetupButton(btn2, "2", pos(1, 3), new Size(btnW, btnH), "#2E2E4E");
            SetupButton(btn3, "3", pos(2, 3), new Size(btnW, btnH), "#2E2E4E");
            SetupButton(btnAdd, "+", pos(3, 3), new Size(btnW, btnH), "#FF8C00");

            // Row 5
            Point zeroPos = pos(0, 4);
            SetupButton(btn0, "0", zeroPos, new Size(btnW * 2 + gap, btnH), "#2E2E4E");
            SetupButton(btnDecimal, ".", pos(2, 4), new Size(btnW, btnH), "#2E2E4E");
            SetupButton(btnEquals, "=", pos(3, 4), new Size(btnW, btnH), "#4CAF50");

            // Add controls
            this.Controls.Add(txtDisplay);
            this.Controls.Add(lblExpression);

            this.Controls.Add(btnClear);
            this.Controls.Add(btnBackspace);
            this.Controls.Add(btnModulo);
            this.Controls.Add(btnDivide);

            this.Controls.Add(btn7);
            this.Controls.Add(btn8);
            this.Controls.Add(btn9);
            this.Controls.Add(btnMultiply);

            this.Controls.Add(btn4);
            this.Controls.Add(btn5);
            this.Controls.Add(btn6);
            this.Controls.Add(btnSubtract);

            this.Controls.Add(btn1);
            this.Controls.Add(btn2);
            this.Controls.Add(btn3);
            this.Controls.Add(btnAdd);

            this.Controls.Add(btn0);
            this.Controls.Add(btnDecimal);
            this.Controls.Add(btnEquals);

            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        // Controls used by Form1
        private System.Windows.Forms.TextBox txtDisplay;
        private System.Windows.Forms.Label lblExpression;

        private System.Windows.Forms.Button btn0;
        private System.Windows.Forms.Button btn1;
        private System.Windows.Forms.Button btn2;
        private System.Windows.Forms.Button btn3;
        private System.Windows.Forms.Button btn4;
        private System.Windows.Forms.Button btn5;
        private System.Windows.Forms.Button btn6;
        private System.Windows.Forms.Button btn7;
        private System.Windows.Forms.Button btn8;
        private System.Windows.Forms.Button btn9;

        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnSubtract;
        private System.Windows.Forms.Button btnMultiply;
        private System.Windows.Forms.Button btnDivide;
        private System.Windows.Forms.Button btnModulo;

        private System.Windows.Forms.Button btnEquals;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnBackspace;
        private System.Windows.Forms.Button btnDecimal;
    }
}
