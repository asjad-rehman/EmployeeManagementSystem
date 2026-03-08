using System.ComponentModel;
using System.Text.RegularExpressions;
using EmployeeManagementSystem.Services;

namespace EmployeeManagementSystem.Views;

public partial class ForgotPassword : ContentPage, INotifyPropertyChanged
{
    private readonly DatabaseService _databaseService;
    private static string _resetCode;
    private static string _resetEmail;

    public ForgotPassword()
    {
        InitializeComponent();
        _databaseService = App.Database;
        BindingContext = this;
    }

    // Email Property
    private string _email;
    public string Email
    {
        get => _email;
        set
        {
            _email = value;
            OnPropertyChanged(nameof(Email));
        }
    }

    // Navigate Back to Login Page
    private async void OnBackButtonClicked(object sender, EventArgs e)
    {
        await App.GoBack();
    }

    // Handle Submit Button Click
    private async void OnSubmitButtonClicked(object sender, EventArgs e)
    {
        statusLabel.IsVisible = false;

        if (string.IsNullOrWhiteSpace(Email) || !IsValidEmail(Email))
        {
            statusLabel.Text = "Please enter a valid email address.";
            statusLabel.TextColor = Colors.Red;
            statusLabel.IsVisible = true;
            return;
        }

        // Check if the email exists in the database
        var user = await _databaseService.GetUserByEmailAsync(Email);
        if (user == null)
        {
            statusLabel.Text = "No account found with this email address.";
            statusLabel.TextColor = Colors.Red;
            statusLabel.IsVisible = true;
            return;
        }

        // Generate a 6-digit verification code
        var random = new Random();
        _resetCode = random.Next(100000, 999999).ToString();
        _resetEmail = Email;

        await DisplayAlert("Verification Code",
            $"Your password reset verification code is: {_resetCode}\n\n(In a production app, this would be sent to your email.)",
            "OK");

        await App.NavigateToPage(new ResetPassword());
    }

    public static string GetResetCode() => _resetCode;
    public static string GetResetEmail() => _resetEmail;

    // Email Validation Method
    private bool IsValidEmail(string email)
    {
        var emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        return Regex.IsMatch(email, emailPattern);
    }

    // Implement INotifyPropertyChanged
    public new event PropertyChangedEventHandler PropertyChanged;
    protected virtual void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
