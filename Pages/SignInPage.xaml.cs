namespace CivicWatch.Pages;
public partial class SignInPage : PanelPage
{
    public SignInPage() => InitializeComponent();
    async void OnSignIn(object? s, EventArgs e) => await NavigateAsync("//main/home");
}
