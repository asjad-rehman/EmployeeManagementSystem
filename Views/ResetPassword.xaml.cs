namespace EmployeeManagementSystem.Views;

public partial class ResetPassword : ContentPage
{
    public ResetPassword()
    {
        InitializeComponent();
    }

    private async void OnBackButtonClicked(object sender, EventArgs e)
    {
        await App.GoBack();
    }

    private async void OnSubmitButtonClicked(object sender, EventArgs e)
    {
        string resetCode = resetCodeEntry.Text;

        if (string.IsNullOrEmpty(resetCode))
        {
            await DisplayAlert("Error", "Please enter the reset code.", "OK");
            return;
        }

        string expectedCode = ForgotPassword.GetResetCode();
        if (resetCode == expectedCode)
        {
            string resetEmail = ForgotPassword.GetResetEmail();
            await App.NavigateToPage(new NewPass(resetEmail));
        }
        else
        {
            await DisplayAlert("Error", "Invalid reset code. Please try again.", "OK");
        }
    }
}
