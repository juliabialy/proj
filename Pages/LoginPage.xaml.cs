using System;
using Microsoft.Maui.Controls;

namespace MauiApp5.Pages;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
    }

    private async void SignIn_Clicked(object sender, EventArgs e)
    {
        var email = EmailEntry.Text?.Trim();
        var password = PasswordEntry.Text;

        ErrorLabel.IsVisible = false;

        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            ShowError("Please enter email and password.");
            return;
        }

        // Demo — przykładowa walidacja
        if (string.Equals(email, "user@example.com", StringComparison.OrdinalIgnoreCase) && password == "password")
        {
            await DisplayAlert("Welcome", $"Signed in as {email}", "OK");
            await Navigation.PushAsync(new MainPage());
        }
        else
        {
            ShowError("Invalid email or password.");
        }
    }

    private void ShowError(string message)
    {
        ErrorLabel.Text = message;
        ErrorLabel.IsVisible = true;
    }

    private async void SignUp_Tapped(object sender, EventArgs e)
    {
        await DisplayAlert("Sign up", "Sign up flow not implemented.", "OK");
    }

    private async void Guest_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new MainPage());
    }
}
