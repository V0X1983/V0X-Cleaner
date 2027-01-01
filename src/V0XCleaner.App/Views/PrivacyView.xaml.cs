using System.Windows.Controls;
using V0XCleaner.App.ViewModels;

namespace V0XCleaner.App.Views;

public partial class PrivacyView : UserControl
{
    public PrivacyView()
    {
        InitializeComponent();
        // L'état est relu à chaque ouverture de la page.
        Loaded += (_, _) => (DataContext as PrivacyViewModel)?.RefreshCommand.Execute(null);
    }
}
