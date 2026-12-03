using System.Globalization;

namespace KardaneshAndroid;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnCalculateClicked(object sender, EventArgs e)
    {
        if (!TryReadScore(WrittenEntry.Text, "کتبی", out int written) ||
            !TryReadScore(PracticalEntry.Text, "عملی", out int practical))
            return;

        // Preserves the original WinForms formula and pass criteria.
        double result = (written * 0.25 + practical * 0.75) / 5.0;

        if (result >= 14 && written >= 50 && practical >= 70)
        {
            ResultEntry.Text = result.ToString(CultureInfo.CurrentCulture);
            StatusLabel.Text = "قبول";
            StatusLabel.TextColor = Colors.Green;
        }
        else
        {
            ResultEntry.Text = "92";
            StatusLabel.Text = "مردود";
            StatusLabel.TextColor = Colors.Red;
        }

        // Match the original program: clear the two input fields after calculation.
        WrittenEntry.Text = string.Empty;
        PracticalEntry.Text = string.Empty;
        await WrittenEntry.FocusAsync();
    }

    private bool TryReadScore(string? input, string label, out int score)
    {
        score = 0;
        string value = (input ?? string.Empty).Trim()
            .Replace('۰', '0').Replace('۱', '1').Replace('۲', '2')
            .Replace('۳', '3').Replace('۴', '4').Replace('۵', '5')
            .Replace('۶', '6').Replace('۷', '7').Replace('۸', '8')
            .Replace('۹', '9')
            .Replace('٠', '0').Replace('١', '1').Replace('٢', '2')
            .Replace('٣', '3').Replace('٤', '4').Replace('٥', '5')
            .Replace('٦', '6').Replace('٧', '7').Replace('٨', '8')
            .Replace('٩', '9');

        if (value.Length == 0)
        {
            ResultEntry.Text = string.Empty;
            StatusLabel.Text = $"نمره {label} را وارد نمایید";
            StatusLabel.TextColor = Colors.Red;
            return false;
        }

        if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out score)
            || score < 0 || score > 100)
        {
            ResultEntry.Text = string.Empty;
            StatusLabel.Text = $"نمره {label} وارد شده اشتباه است";
            StatusLabel.TextColor = Colors.Red;
            return false;
        }

        return true;
    }
}
