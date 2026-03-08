using EmployeeManagementSystem.Services;

namespace EmployeeManagementSystem.Views;

public partial class NewPass : ContentPage
{
    private readonly DatabaseService _databaseService;
    private readonly string _userEmail;

    public NewPass(string userEmail)
    {
        InitializeComponent();
        _databaseService = App.Database;
        _userEmail = userEmail;
    }

    public NewPass() : this(string.Empty)
    {
    }

    private async void OnResetPasswordClicked(object sender, EventArgs e)
    {
        statusLabel.IsVisible = false;

        string newPassword = newPasswordEntry.Text;
        string confirmPassword = confirmPasswordEntry.Text;

        if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 6)
        {
            statusLabel.Text = "Password must be at least 6 characters long.";
            statusLabel.IsVisible = true;
            return;
        }

        if (newPassword != confirmPassword)
        {
            statusLabel.Text = "Passwords do not match.";
            statusLabel.IsVisible = true;
            return;
        }

        try
        {
            bool updated = await _databaseService.UpdateUserPasswordAsync(_userEmail, newPassword);

            if (updated)
            {
                await DisplayAlert("Success", "Your password has been reset successfully!", "OK");
                // Navigate back to login
                if (Application.Current?.MainPage is NavigationPage navigationPage)
                {
                    await navigationPage.PopToRootAsync();
                }
            }
            else
            {
                statusLabel.Text = "Failed to reset password. Account not found.";
                statusLabel.IsVisible = true;
            }
        }
        catch (Exception ex)
        {
            statusLabel.Text = $"Error: {ex.Message}";
            statusLabel.IsVisible = true;
        }
    }

    private async void OnBackToLoginClicked(object sender, EventArgs e)
    {
        if (Application.Current?.MainPage is NavigationPage navigationPage)
        {
            await navigationPage.PopToRootAsync();
        }
    }
}
