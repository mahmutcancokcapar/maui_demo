using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace maui_demo.Controls;

public sealed class StepTrackerView : ContentView
{
    public static readonly BindableProperty StepsProperty =
        BindableProperty.Create(nameof(Steps), typeof(string[]), typeof(StepTrackerView), null, propertyChanged: OnStepsChanged);

    public static readonly BindableProperty CurrentStepProperty =
        BindableProperty.Create(nameof(CurrentStep), typeof(int), typeof(StepTrackerView), 0, propertyChanged: OnCurrentStepChanged);

    public static readonly BindableProperty IsRejectedProperty =
        BindableProperty.Create(nameof(IsRejected), typeof(bool), typeof(StepTrackerView), false, propertyChanged: OnCurrentStepChanged);

    public string[] Steps
    {
        get => (string[])GetValue(StepsProperty);
        set => SetValue(StepsProperty, value);
    }

    public int CurrentStep
    {
        get => (int)GetValue(CurrentStepProperty);
        set => SetValue(CurrentStepProperty, value);
    }

    public bool IsRejected
    {
        get => (bool)GetValue(IsRejectedProperty);
        set => SetValue(IsRejectedProperty, value);
    }

    private static void OnStepsChanged(BindableObject bindable, object oldValue, object newValue)
        => ((StepTrackerView)bindable).Rebuild();

    private static void OnCurrentStepChanged(BindableObject bindable, object oldValue, object newValue)
        => ((StepTrackerView)bindable).Rebuild();

    private void Rebuild()
    {
        if (Steps is null || Steps.Length == 0)
        {
            Content = null;
            return;
        }

        var colorActive = Color.FromArgb("#E8A020");
        var colorCompleted = Color.FromArgb("#0D1B2A");
        var colorPending = Color.FromArgb("#CBD5E1");
        var colorRejected = Color.FromArgb("#E74C3C");
        var colorText = Color.FromArgb("#64748B");
        var colorTextActive = Color.FromArgb("#0D1B2A");

        var rootGrid = new Grid
        {
            RowDefinitions = { new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto) }
        };

        var circleRow = new Grid { ColumnSpacing = 0 };
        var labelRow = new Grid { ColumnSpacing = 0 };

        for (var i = 0; i < Steps.Length; i++)
        {
            circleRow.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            labelRow.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
        }

        for (var i = 0; i < Steps.Length; i++)
        {
            var isCompleted = i < CurrentStep;
            var isActive = i == CurrentStep;
            var circleColor = IsRejected && isActive ? colorRejected
                : isCompleted ? colorCompleted
                : isActive ? colorActive
                : colorPending;

            var circleContainer = new Grid();

            if (i > 0)
            {
                var lineColor = isCompleted ? colorCompleted : colorPending;
                var leftLine = new BoxView
                {
                    HeightRequest = 2,
                    BackgroundColor = lineColor,
                    VerticalOptions = LayoutOptions.Center,
                    HorizontalOptions = LayoutOptions.Fill,
                    Margin = new Thickness(0, 0, 20, 0)
                };
                circleContainer.Children.Add(leftLine);
            }

            if (i < Steps.Length - 1)
            {
                var nextCompleted = (i + 1) <= CurrentStep;
                var rightLine = new BoxView
                {
                    HeightRequest = 2,
                    BackgroundColor = nextCompleted ? colorCompleted : colorPending,
                    VerticalOptions = LayoutOptions.Center,
                    HorizontalOptions = LayoutOptions.Fill,
                    Margin = new Thickness(20, 0, 0, 0)
                };
                circleContainer.Children.Add(rightLine);
            }

            var circle = new Border
            {
                WidthRequest = 32,
                HeightRequest = 32,
                StrokeShape = new Microsoft.Maui.Controls.Shapes.Ellipse(),
                BackgroundColor = circleColor,
                Stroke = Colors.Transparent,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center,
                Content = new Label
                {
                    Text = IsRejected && isActive ? "!" : isCompleted ? "✓" : (i + 1).ToString(),
                    TextColor = Colors.White,
                    FontSize = 12,
                    FontAttributes = FontAttributes.Bold,
                    HorizontalOptions = LayoutOptions.Center,
                    VerticalOptions = LayoutOptions.Center
                }
            };

            circleContainer.Children.Add(circle);
            Grid.SetColumn(circleContainer, i);
            circleRow.Children.Add(circleContainer);

            var label = new Label
            {
                Text = Steps[i],
                FontSize = 10,
                TextColor = isActive ? colorTextActive : colorText,
                FontAttributes = isActive ? FontAttributes.Bold : FontAttributes.None,
                HorizontalOptions = LayoutOptions.Center,
                HorizontalTextAlignment = TextAlignment.Center,
                Margin = new Thickness(0, 4, 0, 0)
            };

            Grid.SetColumn(label, i);
            labelRow.Children.Add(label);
        }

        Grid.SetRow(circleRow, 0);
        Grid.SetRow(labelRow, 1);
        rootGrid.Children.Add(circleRow);
        rootGrid.Children.Add(labelRow);

        Content = rootGrid;
    }
}
