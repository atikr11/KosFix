namespace CivicWatch.Pages;

public class PanelPage : ContentPage
{
    const string Slide = "PanelSlide";

    protected override void OnAppearing()
    {
        base.OnAppearing();
        var panel = Content;
        if (panel is null) return;
        panel.AbortAnimation(Slide);
        panel.TranslationX = 0;
#if IOS
        if (UIKit.UIAccessibility.IsReduceMotionEnabled) return;
#endif
        if (!panel.IsLoaded)
        {
            panel.Loaded -= OnPanelLoaded;
            panel.Loaded += OnPanelLoaded;
            return;
        }
        SlideIn(panel);
    }

    void OnPanelLoaded(object? sender, EventArgs args)
    {
        if (sender is not View panel) return;
        panel.Loaded -= OnPanelLoaded;
        SlideIn(panel);
    }

    static void SlideIn(View panel)
    {
        new Animation(offset => panel.TranslationX = offset, 12, 0, Easing.CubicOut)
            .Commit(panel, Slide, length: 150);
    }

    protected override void OnDisappearing()
    {
        if (Content is { } panel)
        {
            panel.Loaded -= OnPanelLoaded;
            panel.AbortAnimation(Slide);
            panel.TranslationX = 0;
        }
        base.OnDisappearing();
    }

    protected async Task NavigateAsync(Func<string> route)
    {
        if (Shell.Current is AppShell shell && shell.CurrentPage == this)
            await shell.NavigateOnceAsync(route);
    }

    protected Task NavigateAsync(string route) => NavigateAsync(() => route);
}
