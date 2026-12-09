using System;
using System.Drawing;
using System.IO;
using System.Security;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace calculator
{
    public partial class Form1 : Form
    {
        private static readonly Regex TrailingOperand = new Regex(
            @"(?:[0-9]+(?:[.,][0-9]*)?|[.,][0-9]*)(?:[eE][+-]?[0-9]*)?$|[\p{L}]+$");
        private static readonly Regex TrailingFunction = new Regex(
            @"(?<!\p{L})(?:sin|cos|tan|tg|asin|acos|atan|atg|log|ln|sqrt)\s*$",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        private readonly CalculatorCore _core = new CalculatorCore();
        private readonly CalculationLog _log = new CalculationLog(Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "ScientificCalculator", "operations.log"));

        public Form1()
        {
            InitializeComponent();
            angleModeBox.SelectedIndex = 0;
            ActiveControl = richTextBox1;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (angleModeBox.DroppedDown)
                return base.ProcessCmdKey(ref msg, keyData);

            switch (keyData)
            {
                case Keys.Enter:
                    if (historyList.Focused && historyList.SelectedItem is CalculationResult entry)
                        InsertValue(entry.Value);
                    else
                        Evaluate_Click(this, EventArgs.Empty);
                    return true;
                case Keys.Escape:
                    Clear_Click(this, EventArgs.Empty);
                    return true;
                default:
                    return base.ProcessCmdKey(ref msg, keyData);
            }
        }

        private void InsertButton_Click(object sender, EventArgs e)
        {
            if (sender is Button button)
                Insert(button.Tag as string ?? button.Text);
        }

        private void FunctionButton_Click(object sender, EventArgs e)
        {
            if (sender is Button button)
            {
                string argument = richTextBox1.SelectedText;
                Insert(argument.Length == 0 ? button.Text + "(" : $"{button.Text}({argument})");
            }
        }

        private void Insert(string text)
        {
            richTextBox1.SelectedText = text;
            richTextBox1.Focus();
        }

        private void InsertValue(double value)
        {
            int caret = richTextBox1.SelectionStart;
            if (richTextBox1.SelectionLength == 0 && caret == richTextBox1.TextLength)
            {
                string text = richTextBox1.Text;
                if (!text.TrimEnd().EndsWith("(", StringComparison.Ordinal))
                {
                    int start = FindEntryStart(text);
                    richTextBox1.Select(start, caret - start);
                }
            }

            string number = CalculationNumber.Format(value);
            Insert(value < 0 ? $"({number})" : number);
        }

        private void Expression_TextChanged(object sender, EventArgs e)
        {
            resultBox.Clear();
            statusLabel.Text = string.Empty;
        }

        private void AngleMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            _core.AngleMode = angleModeBox.SelectedIndex == 1 ? AngleMode.Radians : AngleMode.Degrees;
            Expression_TextChanged(sender, e);
            richTextBox1.Focus();
        }

        private void Evaluate_Click(object sender, EventArgs e)
        {
            if (TryEvaluate(out CalculationResult result))
                historyList.Items.Insert(0, result);

            richTextBox1.Focus();
        }

        private bool TryEvaluate(out CalculationResult result)
        {
            statusLabel.Text = string.Empty;
            try
            {
                result = _core.Evaluate(richTextBox1.Text);
                ShowResult(result.ValueText);
            }
            catch (CalculatorException error)
            {
                ShowResult(error.Message, true);
                result = null;
                return false;
            }

            try
            {
                _log.Append(result);
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException || error is SecurityException)
            {
                statusLabel.Text = "Не удалось записать вычисление в файл журнала.";
            }

            return true;
        }

        private void ShowResult(string text, bool isError = false)
        {
            resultBox.ForeColor = isError ? Color.Firebrick : SystemColors.WindowText;
            resultBox.Text = text;
        }

        private void History_MouseClick(object sender, MouseEventArgs e)
        {
            int index = historyList.IndexFromPoint(e.Location);
            if (e.Button == MouseButtons.Left && index >= 0)
                InsertValue(((CalculationResult)historyList.Items[index]).Value);
        }

        private void StoreMemory_Click(object sender, EventArgs e)
        {
            if (TryEvaluate(out CalculationResult result))
                _core.Store(result.Value);

            RefreshMemoryIndicator();
        }

        private void RecallMemory_Click(object sender, EventArgs e)
        {
            if (_core.Memory is double value)
                InsertValue(value);
            else
                statusLabel.Text = "Память пуста.";

            richTextBox1.Focus();
        }

        private void ClearMemory_Click(object sender, EventArgs e)
        {
            _core.ClearMemory();
            statusLabel.Text = string.Empty;
            RefreshMemoryIndicator();
        }

        private void AdjustMemory_Click(object sender, EventArgs e)
        {
            if (TryEvaluate(out CalculationResult result))
            {
                try
                {
                    _core.AddToMemory(sender == button_Mminus ? -result.Value : result.Value);
                }
                catch (CalculatorException error)
                {
                    ShowResult(error.Message, true);
                }
            }

            RefreshMemoryIndicator();
        }

        private void RefreshMemoryIndicator()
        {
            memoryIndicator.Visible = _core.Memory.HasValue;
            richTextBox1.Focus();
        }

        private void Clear_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
            Expression_TextChanged(sender, e);
            richTextBox1.Focus();
        }

        private void Backspace_Click(object sender, EventArgs e)
        {
            if (richTextBox1.SelectionLength == 0 && richTextBox1.SelectionStart > 0)
                richTextBox1.Select(richTextBox1.SelectionStart - 1, 1);

            Insert(string.Empty);
        }

        private void ClearEntry_Click(object sender, EventArgs e)
        {
            if (richTextBox1.SelectionLength == 0)
            {
                int caret = richTextBox1.SelectionStart;
                int start = FindEntryStart(richTextBox1.Text.Substring(0, caret));
                richTextBox1.Select(start, caret - start);
            }

            Insert(string.Empty);
        }

        private static int FindEntryStart(string prefix)
        {
            string entry = prefix.TrimEnd();
            while (entry.EndsWith("!", StringComparison.Ordinal))
                entry = entry.Substring(0, entry.Length - 1).TrimEnd();

            int start = entry.Length;
            if (entry.EndsWith(")", StringComparison.Ordinal))
            {
                int depth = 1;
                for (int i = start - 2; i >= 0; i--)
                {
                    if (entry[i] == ')')
                        depth++;
                    if (entry[i] == '(' && --depth == 0)
                    {
                        start = i;
                        break;
                    }
                }
            }
            else if (entry.EndsWith("(", StringComparison.Ordinal))
            {
                start--;
            }
            else
            {
                Match operand = TrailingOperand.Match(entry);
                if (operand.Success && !operand.Value.Equals("mod", StringComparison.OrdinalIgnoreCase))
                    start = operand.Index;
            }

            if (start < entry.Length && entry[start] == '(')
            {
                Match function = TrailingFunction.Match(entry.Substring(0, start));
                if (function.Success)
                    start = function.Index;
            }

            if (start == entry.Length)
                return prefix.Length;

            // Include the sign only if it belongs to this operand.
            while (start > 0)
            {
                string before = entry.Substring(0, start).TrimEnd();
                if (before.Length == 0 || "+-".IndexOf(before[before.Length - 1]) < 0)
                    break;

                int sign = before.Length - 1;
                string toLeft = before.Substring(0, sign).TrimEnd();
                if (toLeft.Length > 0 &&
                    "+-*/^%(".IndexOf(toLeft[toLeft.Length - 1]) < 0 &&
                    !toLeft.EndsWith("mod", StringComparison.OrdinalIgnoreCase))
                    break;

                start = sign;
            }

            return start;
        }
    }
}
