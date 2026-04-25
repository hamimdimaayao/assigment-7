using System;
using System.Drawing;
using System.Windows.Forms;

namespace LabAssignment07
{
    public partial class Form1 : Form
    {
        // -------------------------------------------------------
        // STATE VARIABLES
        // -------------------------------------------------------

        /// <summary>The number entered before an operator is pressed.</summary>
        private double previousValue = 0;

        /// <summary>The currently displayed/entered number.</summary>
        private double currentValue = 0;

        /// <summary>Stores the pending operation (+, −, ×, ÷, %).</summary>
        private string pendingOperation = "";

        /// <summary>
        /// True after an operator or equals is pressed.
        /// Causes the display to clear on the next digit press.
        /// </summary>
        private bool clearOnNextInput = false;

        /// <summary>Tracks whether the result is currently displayed.</summary>
        private bool resultDisplayed = false;

        // -------------------------------------------------------
        // CONSTRUCTOR
        // -------------------------------------------------------

        public Form1()
        {
            InitializeComponent();
            ApplyHoverEffects(); // visual polish

            // Wire up all number buttons to one shared handler
            btn0.Click += BtnNumber_Click;
            btn1.Click += BtnNumber_Click;
            btn2.Click += BtnNumber_Click;
            btn3.Click += BtnNumber_Click;
            btn4.Click += BtnNumber_Click;
            btn5.Click += BtnNumber_Click;
            btn6.Click += BtnNumber_Click;
            btn7.Click += BtnNumber_Click;
            btn8.Click += BtnNumber_Click;
            btn9.Click += BtnNumber_Click;

            // Wire up operator buttons to one shared handler
            btnAdd.Click      += BtnOperator_Click;
            btnSubtract.Click += BtnOperator_Click;
            btnMultiply.Click += BtnOperator_Click;
            btnDivide.Click   += BtnOperator_Click;
            btnModulo.Click   += BtnOperator_Click;

            // Wire up special buttons
            btnEquals.Click    += BtnEquals_Click;
            btnClear.Click     += BtnClear_Click;
            btnBackspace.Click += BtnBackspace_Click;
            btnDecimal.Click   += BtnDecimal_Click;

            // Enable keyboard input for the whole form
            this.KeyPreview = true;
            this.KeyPress   += Form1_KeyPress;

            // Initialize display
            ResetCalculator();
        }

        // -------------------------------------------------------
        // NUMBER BUTTON HANDLER
        // Handles digits 0–9. All number buttons share this handler.
        // -------------------------------------------------------

        private void BtnNumber_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string digit = btn.Text;

            // If display shows "0" or we just finished an operation,
            // replace the display instead of appending.
            if (txtDisplay.Text == "0" || clearOnNextInput)
            {
                txtDisplay.Text = digit;
                clearOnNextInput = false;
                resultDisplayed  = false;
            }
            else
            {
                // Prevent unreasonably long numbers
                if (txtDisplay.Text.Length >= 15) return;
                txtDisplay.Text += digit;
            }

            // Update the live expression label
            UpdateExpressionLabel();
        }

        // -------------------------------------------------------
        // OPERATOR BUTTON HANDLER
        // Handles +, −, ×, ÷, %
        // -------------------------------------------------------

        private void BtnOperator_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            // If there is already a pending operation and the user
            // hasn't entered a new number yet, just update the operator.
            if (clearOnNextInput && !resultDisplayed)
            {
                pendingOperation = btn.Text;
                UpdateExpressionLabel(pendingOperation);
                return;
            }

            // Parse the current display value
            if (!double.TryParse(txtDisplay.Text, out currentValue))
            {
                ShowError("Invalid input");
                return;
            }

            // If there was already a previous operation chained,
            // calculate it before storing the new operator.
            if (!string.IsNullOrEmpty(pendingOperation) && !resultDisplayed)
            {
                double chainResult = Calculate(previousValue, currentValue, pendingOperation);
                if (double.IsNaN(chainResult)) return; // Error was already shown
                previousValue    = chainResult;
                txtDisplay.Text  = FormatResult(chainResult);
            }
            else
            {
                previousValue = currentValue;
            }

            pendingOperation = btn.Text;
            clearOnNextInput = true;
            resultDisplayed  = false;

            // Show expression in the small label (e.g. "8 +")
            lblExpression.Text = $"{FormatResult(previousValue)}  {pendingOperation}";
        }

        // -------------------------------------------------------
        // EQUALS BUTTON HANDLER
        // -------------------------------------------------------

        private void BtnEquals_Click(object sender, EventArgs e)
        {
            // Nothing to calculate if no operator is pending
            if (string.IsNullOrEmpty(pendingOperation)) return;

            if (!double.TryParse(txtDisplay.Text, out currentValue))
            {
                ShowError("Invalid input");
                return;
            }

            // Show full expression in the small label before result
            lblExpression.Text = $"{FormatResult(previousValue)}  {pendingOperation}  " +
                                  $"{FormatResult(currentValue)}  =";

            double result = Calculate(previousValue, currentValue, pendingOperation);
            if (double.IsNaN(result)) return; // Error already shown in Calculate()

            txtDisplay.Text  = FormatResult(result);
            pendingOperation = "";
            clearOnNextInput = true;
            resultDisplayed  = true;

            // Store result as previousValue in case user chains another operation
            previousValue = result;
        }

        // -------------------------------------------------------
        // CLEAR BUTTON HANDLER — resets everything
        // -------------------------------------------------------

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ResetCalculator();
        }

        // -------------------------------------------------------
        // BACKSPACE BUTTON HANDLER — deletes last character
        // -------------------------------------------------------

        private void BtnBackspace_Click(object sender, EventArgs e)
        {
            // Don't backspace into an error message or after result
            if (resultDisplayed || txtDisplay.Text == "0") return;

            if (txtDisplay.Text.Length > 1)
            {
                txtDisplay.Text = txtDisplay.Text[..^1]; // Remove last character
            }
            else
            {
                txtDisplay.Text = "0"; // Last digit removed → show 0
            }
        }

        // -------------------------------------------------------
        // DECIMAL BUTTON HANDLER — adds "." only once per number
        // -------------------------------------------------------

        private void BtnDecimal_Click(object sender, EventArgs e)
        {
            // If we just pressed an operator, start fresh with "0."
            if (clearOnNextInput)
            {
                txtDisplay.Text  = "0.";
                clearOnNextInput = false;
                return;
            }

            // Only add decimal if there isn't one already
            if (!txtDisplay.Text.Contains('.'))
            {
                txtDisplay.Text += ".";
            }
        }

        // -------------------------------------------------------
        // KEYBOARD SUPPORT
        // Allows typing on the keyboard in addition to clicking buttons.
        // -------------------------------------------------------

        private void Form1_KeyPress(object sender, KeyPressEventArgs e)
        {
            switch (e.KeyChar)
            {
                case '0': case '1': case '2': case '3': case '4':
                case '5': case '6': case '7': case '8': case '9':
                    // Simulate the corresponding number button click
                    SimulateNumberClick(e.KeyChar.ToString());
                    break;

                case '+': BtnOperator_Click(btnAdd, EventArgs.Empty);      break;
                case '-': BtnOperator_Click(btnSubtract, EventArgs.Empty); break;
                case '*': BtnOperator_Click(btnMultiply, EventArgs.Empty); break;
                case '/': BtnOperator_Click(btnDivide, EventArgs.Empty);   break;
                case '%': BtnOperator_Click(btnModulo, EventArgs.Empty);   break;
                case '=':
                case '\r': BtnEquals_Click(btnEquals, EventArgs.Empty);    break;
                case '.': BtnDecimal_Click(btnDecimal, EventArgs.Empty);   break;
                case '\b': BtnBackspace_Click(btnBackspace, EventArgs.Empty); break;
                case 'c':
                case 'C': BtnClear_Click(btnClear, EventArgs.Empty);       break;
            }

            // Prevent the keypress from doing anything else
            e.Handled = true;
        }

        // -------------------------------------------------------
        // CORE CALCULATION ENGINE
        // Performs the actual math and returns the result.
        // Returns double.NaN on error (error message shown internally).
        // -------------------------------------------------------

        private double Calculate(double a, double b, string op)
        {
            switch (op)
            {
                case "+": return a + b;
                case "−": return a - b;
                case "×": return a * b;

                case "÷":
                    if (b == 0)
                    {
                        ShowError("Cannot divide by zero");
                        return double.NaN;
                    }
                    return a / b;

                case "%":
                    // Modulo: returns a % b (remainder)
                    if (b == 0)
                    {
                        ShowError("Cannot mod by zero");
                        return double.NaN;
                    }
                    return a % b;

                default:
                    ShowError("Unknown operation");
                    return double.NaN;
            }
        }

        // -------------------------------------------------------
        // HELPER — FORMAT RESULT
        // Removes trailing zeros after decimal point for clean display.        
        // -------------------------------------------------------

        private string FormatResult(double value)
        {
            // If the number is too large or too small, use exponential notation
            if (Math.Abs(value) > 999_999_999_999 || 
               (value != 0 && Math.Abs(value) < 0.000001))
            {
                return value.ToString("G10");
            }

            // Remove unnecessary trailing decimal zeros (e.g. 6.0 → 6)
            string result = value.ToString("G15");
            return result;
        }

        // -------------------------------------------------------
        // HELPER — RESET CALCULATOR to initial state
        // -------------------------------------------------------

        private void ResetCalculator()
        {
            txtDisplay.Text  = "0";
            lblExpression.Text = "";
            previousValue    = 0;
            currentValue     = 0;
            pendingOperation = "";
            clearOnNextInput = false;
            resultDisplayed  = false;
        }

        // -------------------------------------------------------
        // HELPER — SHOW ERROR MESSAGE on the display
        // -------------------------------------------------------

        private void ShowError(string message)
        {
            txtDisplay.Text    = message;
            lblExpression.Text = "";
            pendingOperation   = "";
            clearOnNextInput   = true;
            resultDisplayed    = true;
        }

        // -------------------------------------------------------
        // HELPER — UPDATE EXPRESSION LABEL
        // Shows "previousValue  operator" in the small label above
        // -------------------------------------------------------

        private void UpdateExpressionLabel(string op = "")
        {
            if (!string.IsNullOrEmpty(pendingOperation))
            {
                lblExpression.Text = $"{FormatResult(previousValue)}  {pendingOperation}";
            }
        }

        // -------------------------------------------------------
        // HELPER — SIMULATE NUMBER BUTTON CLICK from keyboard
        // -------------------------------------------------------

        private void SimulateNumberClick(string digit)
        {
            // Find the matching button by its Text property and fire its Click
            Button[] numberButtons = { btn0, btn1, btn2, btn3, btn4,
                                       btn5, btn6, btn7, btn8, btn9 };
            foreach (Button b in numberButtons)
            {
                if (b.Text == digit)
                {
                    BtnNumber_Click(b, EventArgs.Empty);
                    return;
                }
            }
        }

        // -------------------------------------------------------
        // HOVER EFFECTS (VISUAL POLISH)
        // -------------------------------------------------------

        private void ApplyHoverEffects()
        {
            // Collect all buttons on the form
            Button[] allButtons = {
                btn0, btn1, btn2, btn3, btn4, btn5, btn6, btn7, btn8, btn9,
                btnAdd, btnSubtract, btnMultiply, btnDivide, btnModulo,
                btnEquals, btnClear, btnBackspace, btnDecimal
            };

            foreach (Button btn in allButtons)
            {
                // Store the original color so we can restore it on mouse leave
                Color originalColor = btn.BackColor;

                // Brighten the button on hover
                btn.MouseEnter += (s, e) =>
                {
                    btn.BackColor = LightenColor(btn.BackColor, 30);
                };

                // Restore the original color when mouse leaves
                btn.MouseLeave += (s, e) =>
                {
                    btn.BackColor = originalColor;
                };
            }
        }

        /// <summary>
        /// Lightens a color by adding the specified amount to each RGB channel.
        /// Clamps to 255 so we never overflow.
        /// </summary>
        private Color LightenColor(Color color, int amount)
        {
            return Color.FromArgb(
                color.A,
                Math.Min(255, color.R + amount),
                Math.Min(255, color.G + amount),
                Math.Min(255, color.B + amount)
            );
        }
    }
}
