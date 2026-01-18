using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using CommunityToolkit.Maui.Core;

namespace StatusBarColorDemo;

public sealed class MainPageViewModel : INotifyPropertyChanged
{
    public MainPageViewModel()
    {
        UpdateStatusBarCommand = new Command(UpdateStatusBarStyles);
    }
    public ICommand UpdateStatusBarCommand { get; private set; }

    public Color StatusBarColor
    {
        get;
        set
        {
            field = value;
            OnPropertyChanged();
        }
    } = Colors.Red;

    public StatusBarStyle StatusBarStyle
    {
        get;
        set
        {
            field = value;
            OnPropertyChanged();
        }
    } = StatusBarStyle.DarkContent;

    private void UpdateStatusBarStyles()
    {
        StatusBarColor = Colors.Yellow;
        StatusBarStyle = StatusBarStyle.LightContent;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    private bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return false;
        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }
}