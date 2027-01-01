using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using V0XCleaner.Core.Abstractions;
using V0XCleaner.Services.Privacy;
using V0XCleaner.Services.Startup;

namespace V0XCleaner.App.ViewModels;

public sealed class PrivacyItemViewModel(PrivacyViewModel owner, PrivacySetting setting, bool isProtected, bool canChange) : ObservableObject
{
    private bool _isProtected = isProtected;

    public PrivacySetting Setting { get; } = setting;

    public string Title => Setting.Title;

    public StartupAdvice Advice => Setting.Advice;

    public string Purpose => Setting.Advice.Purpose;

    /// <summary>Faux quand il faut les droits administrateur pour ce réglage.</summary>
    public bool CanChange { get; } = canChange;

    public string Note => !CanChange ? "Administrateur requis" : Setting.Recommended ? string.Empty : "Au choix";

    public bool IsProtected
    {
        get => _isProtected;
        set
        {
            if (value != _isProtected)
            {
                owner.Apply(this, value);
            }
        }
    }

    /// <summary>Affiche l'état réel relu dans le registre.</summary>
    internal void Show(bool value)
    {
        _isProtected = value;
        OnPropertyChanged(nameof(IsProtected));
    }
}

public sealed record PrivacyGroupViewModel(string Title, IReadOnlyList<PrivacyItemViewModel> Items);

public partial class PrivacyViewModel : ObservableObject
{
    private readonly IPrivacyManager _privacy;
    private readonly IElevationService _elevation;

    [ObservableProperty]
    private IReadOnlyList<PrivacyGroupViewModel> _groups = [];

    [ObservableProperty]
    private string _headline = string.Empty;

    [ObservableProperty]
    private string _statusMessage = "Rien n'est modifié tant que vous n'activez pas un interrupteur. Chaque changement est réversible.";

    public PrivacyViewModel(IPrivacyManager privacy, IElevationService elevation)
    {
        _privacy = privacy;
        _elevation = elevation;
        Refresh();
    }

    private IEnumerable<PrivacyItemViewModel> Items => Groups.SelectMany(g => g.Items);

    /// <summary>Relit l'état réel : Windows ou un autre outil a pu changer un réglage.</summary>
    [RelayCommand]
    private void Refresh()
    {
        Groups = _privacy.GetSettings()
            .Select(s => new PrivacyItemViewModel(this, s, _privacy.IsProtected(s), !s.RequiresAdmin || _elevation.IsElevated))
            .GroupBy(i => i.Setting.Category)
            .Select(g => new PrivacyGroupViewModel(g.Key, g.ToList()))
            .ToList();
        UpdateHeadline();
    }

    [RelayCommand]
    private void ProtectAll()
    {
        var done = 0;
        string? firstError = null;
        foreach (var item in Items.Where(i => i.CanChange && i.Setting.Recommended && !i.IsProtected).ToList())
        {
            var error = _privacy.SetProtected(item.Setting, true);
            item.Show(_privacy.IsProtected(item.Setting));
            if (error is null)
            {
                done++;
            }
            else
            {
                firstError ??= $"{item.Title} : {error}";
            }
        }

        var waiting = Items.Count(i => !i.CanChange && i.Setting.Recommended && !i.IsProtected);
        StatusMessage = firstError
            ?? (done == 1 ? "1 protection activée." : $"{done} protections activées.")
            + (waiting > 0 ? $" {waiting} de plus demandent les droits administrateur." : string.Empty);
        UpdateHeadline();
    }

    internal void Apply(PrivacyItemViewModel item, bool protect)
    {
        var error = _privacy.SetProtected(item.Setting, protect);
        item.Show(_privacy.IsProtected(item.Setting));
        StatusMessage = error is not null ? $"{item.Title} : {error}"
            : protect ? $"{item.Title} : bloqué."
            : $"{item.Title} : réglage d'origine remis.";
        UpdateHeadline();
    }

    private void UpdateHeadline()
    {
        var total = Items.Count();
        Headline = $"{Items.Count(i => i.IsProtected)} protection(s) activée(s) sur {total}";
    }
}
