using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using V0XCleaner.Services.Startup;

namespace V0XCleaner.App.Controls;

public partial class HelpBadge : UserControl
{
    public static readonly DependencyProperty TitleProperty =
        DependencyProperty.Register(nameof(Title), typeof(string), typeof(HelpBadge));

    public static readonly DependencyProperty QuestionProperty =
        DependencyProperty.Register(nameof(Question), typeof(string), typeof(HelpBadge));

    public static readonly DependencyProperty AdviceProperty =
        DependencyProperty.Register(nameof(Advice), typeof(StartupAdvice), typeof(HelpBadge));

    public HelpBadge() => InitializeComponent();

    public string? Title
    {
        get => (string?)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public string? Question
    {
        get => (string?)GetValue(QuestionProperty);
        set => SetValue(QuestionProperty, value);
    }

    public StartupAdvice? Advice
    {
        get => (StartupAdvice?)GetValue(AdviceProperty);
        set => SetValue(AdviceProperty, value);
    }

    private void Button_Click(object sender, RoutedEventArgs e)
    {
        if (Advice?.SearchUri is not { } uri)
        {
            return;
        }

        try
        {
            Process.Start(new ProcessStartInfo(uri.AbsoluteUri) { UseShellExecute = true });
        }
        catch (Exception ex) when (ex is InvalidOperationException or Win32Exception)
        {
            MessageBox.Show("Impossible d'ouvrir le navigateur.", "Recherche Web", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
