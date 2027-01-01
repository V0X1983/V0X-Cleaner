using System.Windows.Controls;
using V0XCleaner.App.ViewModels;

namespace V0XCleaner.App.Views;

public partial class SoftwareUpdatesView : UserControl
{
    public SoftwareUpdatesView()
    {
        InitializeComponent();
        // Recherche lancée à la première ouverture seulement : elle est longue et « Analyser » permet de la refaire.
        Loaded += (_, _) =>
        {
            if (DataContext is SoftwareUpdatesViewModel { HasScanned: false } viewModel && viewModel.ScanCommand.CanExecute(null))
            {
                viewModel.ScanCommand.Execute(null);
            }
        };
    }
}
