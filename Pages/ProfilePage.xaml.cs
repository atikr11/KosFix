namespace CivicWatch.Pages;
public partial class ProfilePage : PanelPage
{
    public ProfilePage() => InitializeComponent();
    async void OnSignOut(object? s, EventArgs e) => await NavigateAsync("//signin");
}
