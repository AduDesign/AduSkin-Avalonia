using Avalonia;
using Avalonia.Styling;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AduSkin.Avalonia.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    public string Greeting => "Welcome to AduSKin-Avalonia!";

    [ObservableProperty] private string _themeName = Application.Current.RequestedThemeVariant.ToString();

    [RelayCommand]
    private void SwitchTheme()
    {
        if (Application.Current is null)
            return;
        var oldTheme = Application.Current.RequestedThemeVariant;
        ThemeVariant newTheme = ThemeVariant.Default;
        switch (oldTheme.ToString())
        {
            case "Default":
                newTheme = ThemeVariant.Light;
                break;
            case "Light":
                newTheme = ThemeVariant.Dark;
                break;
            case "Dark":
                newTheme = ThemeVariant.Default;
                break;
        }

        ThemeName = newTheme.ToString();
        Application.Current.RequestedThemeVariant = newTheme;
    }
}