using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using V0XCleaner.App.ViewModels;
using V0XCleaner.Services.Startup;

namespace V0XCleaner.App.Views;

public partial class StartupManagerView : UserControl
{
    public StartupManagerView()
    {
        InitializeComponent();
        // Rechargé à chaque ouverture de la page : l'état peut avoir changé ailleurs (Gestionnaire des tâches, Paramètres).
        Loaded += (_, _) =>
        {
            if (DataContext is StartupManagerViewModel viewModel && viewModel.RefreshCommand.CanExecute(null))
            {
                viewModel.RefreshCommand.Execute(null);
            }
        };
    }

    /// <summary>Pastille « ? » : ouvre une recherche dans le navigateur, seulement pour un élément non reconnu.</summary>
    private void HelpButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: StartupAdvice { SearchUri: { } uri } })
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

    /// <summary>Menu « ... » d'une ligne : suppression de l'entrée, après confirmation.</summary>
    private void MoreButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: StartupEntryViewModel entry } button || DataContext is not StartupManagerViewModel viewModel)
        {
            return;
        }

        var menu = new ContextMenu { PlacementTarget = button, Placement = PlacementMode.Bottom };
        var delete = new MenuItem { Header = "Supprimer l'entrée" };
        delete.Click += async (_, _) =>
        {
            var result = MessageBox.Show(
                $"Supprimer définitivement « {entry.Name} » du démarrage ?\n\n" +
                "Pour simplement l'empêcher de démarrer, utilisez plutôt l'interrupteur (l'entrée est conservée et réactivable).",
                "Confirmer la suppression",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning,
                MessageBoxResult.No);

            if (result == MessageBoxResult.Yes)
            {
                await viewModel.DeleteEntryCommand.ExecuteAsync(entry);
            }
        };
        menu.Items.Add(delete);
        menu.IsOpen = true;
    }
}
