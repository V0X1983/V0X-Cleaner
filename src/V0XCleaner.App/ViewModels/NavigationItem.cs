namespace V0XCleaner.App.ViewModels;

/// <summary>Une entrée du menu latéral principal.</summary>
public sealed class NavigationItem
{
    public required string Key { get; init; }
    public required string Title { get; init; }
    public required string Glyph { get; init; }

    /// <summary>Image du menu.</summary>
    public string Icon => $"pack://application:,,,/Resources/Icons/{Key}.png";

    /// <summary>Même dessin sans la tuile de fond, pour le thème sombre.</summary>
    public string DarkIcon => Icon.Replace("/Icons/", "/Icons/Dark/");

    /// <summary>Infobulle du menu ; aucune si absente.</summary>
    public string? Help { get; init; }

    public override string ToString() => Title;
}
