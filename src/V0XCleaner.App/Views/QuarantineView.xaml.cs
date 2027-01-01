using System.Windows;
using System.Windows.Controls;
using V0XCleaner.App.ViewModels;

namespace V0XCleaner.App.Views;

public partial class QuarantineView : UserControl
{
    public QuarantineView()
    {
        InitializeComponent();
        // Rechargé à chaque ouverture : le Nettoyeur a pu ajouter des fichiers entre-temps.
        Loaded += (_, _) =>
        {
            if (DataContext is QuarantineViewModel viewModel && viewModel.RefreshCommand.CanExecute(null))
            {
                viewModel.RefreshCommand.Execute(null);
            }
        };
    }

    private void PurgeAllButton_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is not QuarantineViewModel viewModel)
        {
            return;
        }

        var result = MessageBox.Show(
            "Supprimer définitivement tous les fichiers en quarantaine ?\n\nCette action est irréversible.",
            "Confirmer la suppression",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning,
            MessageBoxResult.No);

        if (result == MessageBoxResult.Yes)
        {
            viewModel.PurgeAllCommand.Execute(null);
        }
    }
}
