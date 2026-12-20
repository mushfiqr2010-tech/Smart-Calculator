using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace SmartCalculator;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new CalculatorForm());
    }
}

public sealed class CalculatorForm : Form
{
    private readonly Label expression = new();
    private readonly Label display = new();
    private string current = "0";
    private double? stored;
    private string? op;
    private bool replace = false;

    public CalculatorForm()
    {
        Text = "Smart Calculator";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(360, 510);
        MinimumSize = new Size(340, 480);
        BackColor = Color.FromArgb(11, 16, 32);
        ForeColor = Color.FromArgb(244, 247, 255);
        Font = new Font("Segoe UI", 11F);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        KeyPreview = true;

        var title = new Label {
            Text = "✦  SMART CALCULATOR",
            ForeColor = Color.FromArgb(190, 205, 255),
            Font = new Font("Segoe UI Semibold", 12F),
            Dock = DockStyle.Top, Height = 48, TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(16, 0, 0, 0)
        };
        Controls.Add(title);

        var screen = new Panel {
            BackColor = Color.FromArgb(17, 26, 48),
            Location = new Point(16, 58), Size = new Size(328, 112)
        };
        expression.SetBounds(12, 12, 300, 26);
        expression.TextAlign = ContentAlignment.MiddleRight;
        expression.ForeColor = Color.FromArgb(153, 169, 199);
        expression.Font = new Font("Segoe UI", 11F);
        display.SetBounds(12, 42, 300, 58);
        display.Text = "0";
        display.TextAlign = ContentAlignment.MiddleRight;
        display.Font = new Font("Segoe UI Semibold", 27F);
        screen.Controls.Add(expression);
        screen.Controls.Add(display);
        Controls.Add(screen);

        string[,] keys = {
            {"AC", "⌫", "%", "÷"},
            {"7", "8", "9", "×"},
            {"4", "5", "6", "−"},
            {"1", "2", "3", "+"},
            {"0", ".", "=", ""}
        };
        for (int r = 0; r < 5; r++)
        for (int c = 0; c < 4; c++)
        {
            string text = keys[r,c];
            if (text == "") continue;
            var b = new Button {
                Text = text,
                Bounds = new Rectangle(16 + c * 84, 185 + r * 62, 76, 54),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 16F),
                ForeColor = Color.FromArgb(244, 247, 255),
                BackColor = text switch {
                    "AC" or "⌫" or "%" => Color.FromArgb(38, 54, 86),
                    "÷" or "×" or "−" or "+" => Color.FromArgb(41, 59, 101),
                    "=" => Color.FromArgb(103, 128, 239),
                    _ => Color.FromArgb(32, 43, 69)
                },
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            if (text == "0") b.Bounds = new Rectangle(16, 433, 160, 54);
            b.Click += (_, _) => HandleKey(text);
            Controls.Add(b);
        }

        var footer = new Label {
            Text = "Offline • Simple • Made for learning",
            ForeColor = Color.FromArgb(135, 150, 180),
            Bounds = new Rectangle(16, 488, 328, 18),
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 8.5F)
        };
        Controls.Add(footer);
        KeyDown += HandleKeyboard;
    }

    private void Render() { display.Text = current; }

    private void HandleKey(string key)
    {
        if (key.Length == 1 && char.IsDigit(key[0])) { Digit(key); return; }
        switch (key)
        {
            case ".": if (replace) { current = "0."; replace = false; } else if (!current.Contains('.')) current += "."; break;
            case "AC": current = "0"; stored = null; op = null; replace = false; expression.Text = ""; break;
            case "⌫": if (!replace) current = current.Length > 1 ? current[..^1] : "0"; break;
            case "%": if (double.TryParse(current, CultureInfo.InvariantCulture, out var p)) current = (p / 100).ToString("G10", CultureInfo.InvariantCulture); break;
            case "+": case "−": case "×": case "÷": Choose(key); break;
            case "=": EqualsResult(); break;
        }
        Render();
    }

    private void Digit(string digit)
    {
        if (replace) { current = digit; replace = false; }
        else if (current == "0") current = digit;
        else if (current.Length < 16) current += digit;
        Render();
    }

    private void Choose(string next)
    {
        if (!double.TryParse(current, CultureInfo.InvariantCulture, out var n)) return;
        if (op != null && stored.HasValue && !replace)
        {
            var result = Compute(stored.Value, n, op);
            if (!result.HasValue) { Error(); return; }
            stored = result.Value;
            current = result.Value.ToString("G10", CultureInfo.InvariantCulture);
        }
        else stored = n;
        op = next;
        expression.Text = current + " " + next;
        replace = true;
        Render();
    }

    private static double? Compute(double a, double b, string operation) => operation switch
    {
        "+" => a + b, "−" => a - b, "×" => a * b,
        "÷" => b == 0 ? null : a / b, _ => b
    };

    private void EqualsResult()
    {
        if (op == null || !stored.HasValue || !double.TryParse(current, CultureInfo.InvariantCulture, out var b)) return;
        var a = stored.Value;
        var result = Compute(a, b, op);
        expression.Text = $"{a} {op} {b} =";
        if (!result.HasValue) { Error(); return; }
        current = result.Value.ToString("G10", CultureInfo.InvariantCulture);
        stored = null; op = null; replace = true;
    }

    private void Error()
    {
        current = "Cannot divide by 0";
        stored = null; op = null; replace = true;
        expression.Text = "";
    }

    private void HandleKeyboard(object? sender, KeyEventArgs e)
    {
        string? key = e.KeyCode switch {
            Keys.Enter => "=", Keys.Escape => "AC", Keys.Back => "⌫",
            Keys.Add => "+", Keys.Subtract => "−", Keys.Multiply => "×",
            Keys.Divide => "÷", Keys.Decimal => ".", _ => null
        };
        if (key != null) { HandleKey(key); e.SuppressKeyPress = true; }
        else if (e.KeyCode >= Keys.D0 && e.KeyCode <= Keys.D9) HandleKey(((int)e.KeyCode - (int)Keys.D0).ToString());
        else if (e.KeyCode >= Keys.NumPad0 && e.KeyCode <= Keys.NumPad9) HandleKey(((int)e.KeyCode - (int)Keys.NumPad0).ToString());
    }
}
