using System.Windows.Input;

namespace maui_demo.Controls;

/// <summary>
/// A ContentView wrapper that adds a press-fade animation before executing a command.
/// Use in DataTemplates instead of TapGestureRecognizer to get tap feedback.
/// </summary>
public sealed class TappableRow : ContentView
{
    public static readonly BindableProperty CommandProperty =
        BindableProperty.Create(nameof(Command), typeof(ICommand), typeof(TappableRow));

    public static readonly BindableProperty CommandParameterProperty =
        BindableProperty.Create(nameof(CommandParameter), typeof(object), typeof(TappableRow));

    public ICommand? Command
    {
        get => (ICommand?)GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    public object? CommandParameter
    {
        get => GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
    }

    public TappableRow()
    {
        var tap = new TapGestureRecognizer();
        tap.Tapped += OnTapped;
        GestureRecognizers.Add(tap);
    }

    private async void OnTapped(object? sender, TappedEventArgs e)
    {
        await this.FadeToAsync(0.5, 70, Easing.CubicIn);
        await this.FadeToAsync(1.0, 130, Easing.CubicOut);

        if (Command?.CanExecute(CommandParameter) == true)
            Command.Execute(CommandParameter);
    }
}
