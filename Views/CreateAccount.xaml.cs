using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.Services;
using System.Text.RegularExpressions;

namespace EmployeeManagementSystem.Views;

public partial class CreateAccount : ContentPage
{
    private readonly DatabaseService _databaseService;

    public CreateAccount()
    {
        InitializeComponent();
        _databaseService = App.Database;
        rolePicker.SelectedIndex = 0;
    }

    private async void OnCreateAccountButtonClicked(object sender, EventArgs e)
    {
        statusLabel.IsVisible = false;

        string name = nameEntry.Text?.Trim();
        string email = emailEntry.Text?.Trim();
        string password = passwordEntry.Text;
        string confirmPassword = confirmPasswordEntry.Text;
        string role = rolePicker.SelectedItem?.ToString() ?? "User";

        // Validate name
        if (string.IsNullOrWhiteSpace(name))
        {
            ShowError("Please enter your name.");
            return;
        }

        // Validate email
        if (string.IsNullOrWhiteSpace(email) || !IsValidEmail(email))
        {
            ShowError("Please enter a valid email address.");
            return;
        }

        // Validate password
        if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
        {
            ShowError("Password must be at least 6 characters long.");
            return;
        }

        // Validate password confirmation
        if (password != confirmPassword)
        {
            ShowError("Passwords do not match.");
            return;
        }

        try
        {
            // Check if email already exists
            var existingUser = await _databaseService.GetUserByEmailAsync(email);
            if (existingUser != null)
            {
                ShowError("An account with this email already exists.");
                return;
            }

            // Create the user account with hashed password
            var newUser = new UserAccount
            {
                Email = email,
                PasswordHash = DatabaseService.HashPassword(password),
                Role = role
            };

            await _databaseService.AddUserAccountAsync(newUser);

            // Store session info
            Preferences.Set("CurrentUserSessionId", newUser.UserID);
            Preferences.Set("CurrentUserEmail", email);
            Preferences.Set("CurrentUserName", name);

            await DisplayAlert("Success", "Account created successfully!", "OK");
            await App.NavigateToPage(new Dashboard());
        }
        catch (Exception ex)
        {
            ShowError($"Failed to create account: {ex.Message}");
        }
    }

    private void ShowError(string message)
    {
        statusLabel.Text = message;
        statusLabel.IsVisible = true;
    }

    private bool IsValidEmail(string email)
    {
        string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        return Regex.IsMatch(email, pattern);
    }

    private async void OnBackButtonClicked(object sender, EventArgs e)
    {
        await App.GoBack();
    }
}
