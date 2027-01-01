using Microsoft.Win32;
using V0XCleaner.Services.Startup;

namespace V0XCleaner.Services.Privacy;

/// <summary>Une valeur DWORD à écrire pour couper une collecte.</summary>
/// <param name="Default">Valeur d'origine de Windows ; null = la valeur n'existe pas par défaut.</param>
public sealed record PrivacyValue(RegistryHive Hive, string Path, string Name, int Protected, int? Default = null);

/// <summary>Un réglage de la page Vie privée.</summary>
/// <param name="Recommended">Inclus dans « Tout protéger » : aucune fonction courante n'est perdue.</param>
/// <param name="RequiredKey">Si renseignée et absente, le réglage ne concerne pas ce PC.</param>
public sealed record PrivacySetting(
    string Id,
    string Category,
    string Title,
    StartupAdvice Advice,
    IReadOnlyList<PrivacyValue> Values,
    bool Recommended = true,
    string? RequiredKey = null)
{
    public bool RequiresAdmin => Values.Any(v =>
        v.Hive == RegistryHive.LocalMachine || v.Path.StartsWith(@"Software\Policies\", StringComparison.OrdinalIgnoreCase));
}

public static class PrivacyCatalog
{
    private const string Safe = "Oui. ";
    private const string CurrentVersion = @"Software\Microsoft\Windows\CurrentVersion\";
    private const string Policies = @"SOFTWARE\Policies\Microsoft\";
    private const string DiagTrackKey = @"SYSTEM\CurrentControlSet\Services\DiagTrack";

    private const string Ads = "Publicité et suggestions";
    private const string Tracking = "Suivi de ce que vous faites";
    private const string Diagnostics = "Données envoyées à Microsoft";

    private static PrivacyValue User(string path, string name, int value, int? original = null) =>
        new(RegistryHive.CurrentUser, path, name, value, original);

    private static PrivacyValue Machine(string path, string name, int value, int? original = null) =>
        new(RegistryHive.LocalMachine, path, name, value, original);

    private static PrivacyValue Suggestion(string name) => User(CurrentVersion + "ContentDeliveryManager", name, 0);

    public static IReadOnlyList<PrivacySetting> All { get; } =
    [
        new("advertising-id", Ads, "Identifiant publicitaire",
            new("Un numéro unique que les applications utilisent pour vous suivre et cibler les publicités.",
                Safe + "Vous verrez autant de publicités, mais moins ciblées."),
            [User(CurrentVersion + "AdvertisingInfo", "Enabled", 0)]),

        new("suggestions", Ads, "Publicités et suggestions de Windows",
            new("Applications proposées dans le menu Démarrer, conseils et offres dans Paramètres, applications installées toutes seules.",
                Safe + "Vos applications ne changent pas."),
            [
                Suggestion("SystemPaneSuggestionsEnabled"), Suggestion("SilentInstalledAppsEnabled"),
                Suggestion("SubscribedContent-338389Enabled"), Suggestion("SubscribedContent-338393Enabled"),
                Suggestion("SubscribedContent-353694Enabled"), Suggestion("SubscribedContent-353696Enabled")
            ]),

        new("tailored", Ads, "Offres basées sur vos données de diagnostic",
            new("Microsoft se sert de vos données de diagnostic pour personnaliser ses publicités et conseils.",
                Safe + "Rien d'autre ne change."),
            [User(CurrentVersion + "Privacy", "TailoredExperiencesWithDiagnosticDataEnabled", 0)]),

        new("bing-search", Ads, "Recherche Web dans le menu Démarrer",
            new("Ce que vous tapez dans la recherche de Windows est envoyé à Bing.",
                Safe + "La recherche de vos fichiers et applications continue de fonctionner. Prend effet à la prochaine ouverture de session."),
            [User(@"Software\Policies\Microsoft\Windows\Explorer", "DisableSearchBoxSuggestions", 1)]),

        new("app-launches", Tracking, "Suivi des applications lancées",
            new("Windows note les applications que vous ouvrez pour classer le menu Démarrer et la recherche.",
                Safe + "La liste « les plus utilisées » ne se remplira plus."),
            [User(CurrentVersion + @"Explorer\Advanced", "Start_TrackProgs", 0)]),

        new("typing", Tracking, "Collecte de la frappe et de l'écriture",
            new("Windows apprend de ce que vous tapez et écrivez au stylet pour ses suggestions.",
                Safe + "Le clavier fonctionne, les suggestions seront moins personnalisées."),
            [
                User(@"Software\Microsoft\InputPersonalization", "RestrictImplicitTextCollection", 1),
                User(@"Software\Microsoft\InputPersonalization", "RestrictImplicitInkCollection", 1),
                User(@"Software\Microsoft\Personalization\Settings", "AcceptedPrivacyPolicy", 0)
            ]),

        new("speech", Tracking, "Reconnaissance vocale en ligne",
            new("Votre voix est envoyée à Microsoft pour être transcrite.",
                "Oui, si vous ne dictez pas. La saisie vocale en ligne (Windows + H) ne fonctionnera plus."),
            [User(@"Software\Microsoft\Speech_OneCore\Settings\OnlineSpeechPrivacy", "HasAccepted", 0)],
            Recommended: false),

        new("language-list", Tracking, "Liste de vos langues donnée aux sites Web",
            new("Les sites Web peuvent lire la liste des langues de Windows, ce qui aide à vous reconnaître.",
                Safe + "Certains sites peuvent s'afficher dans la langue par défaut."),
            [User(@"Control Panel\International\User Profile", "HttpAcceptLanguageOptOut", 1)]),

        new("activity-history", Tracking, "Historique d'activité",
            new("Windows garde la liste de ce que vous avez ouvert et peut l'envoyer à votre compte Microsoft.",
                Safe + "Vos fichiers et votre historique de navigation ne sont pas touchés."),
            [
                Machine(Policies + @"Windows\System", "EnableActivityFeed", 0),
                Machine(Policies + @"Windows\System", "PublishUserActivities", 0),
                Machine(Policies + @"Windows\System", "UploadUserActivities", 0)
            ]),

        new("recall", Tracking, "Captures d'écran de Recall (IA)",
            new("Sur les PC Copilot+, Recall photographie régulièrement l'écran pour retrouver ce que vous avez vu.",
                Safe + "Sans effet sur un PC qui n'a pas Recall."),
            [Machine(Policies + @"Windows\WindowsAI", "DisableAIDataAnalysis", 1)]),

        new("location", Tracking, "Localisation",
            new("Windows et les applications peuvent savoir où se trouve ce PC.",
                "Ça dépend. La météo locale, les cartes et « Localiser mon appareil » ne fonctionneront plus."),
            [Machine(Policies + @"Windows\LocationAndSensors", "DisableLocation", 1)],
            Recommended: false),

        new("telemetry", Diagnostics, "Données de diagnostic facultatives",
            new("Détails sur votre usage du PC (applications, sites, pannes) envoyés à Microsoft.",
                Safe + "Réduit au minimum obligatoire : Windows Famille et Pro ne permettent pas de tout couper. Les mises à jour continuent."),
            [Machine(Policies + @"Windows\DataCollection", "AllowTelemetry", 1)]),

        new("diagtrack", Diagnostics, "Service de télémétrie (DiagTrack)",
            new("Le service Windows qui rassemble et envoie les données de diagnostic.",
                Safe + "Prend effet au prochain redémarrage. Le programme Windows Insider en a besoin."),
            [Machine(DiagTrackKey, "Start", 4, 2)],
            RequiredKey: DiagTrackKey),

        new("feedback", Diagnostics, "Demandes d'avis de Windows",
            new("Fenêtres qui vous demandent votre avis et l'envoient à Microsoft.",
                Safe + "Vous pouvez toujours donner votre avis vous-même."),
            [User(@"Software\Microsoft\Siuf\Rules", "NumberOfSIUFInPeriod", 0)]),

        new("edge", Diagnostics, "Données envoyées par Microsoft Edge",
            new("Edge envoie des informations sur votre navigation et s'en sert pour les publicités.",
                Safe + "Edge affichera « géré par votre organisation » : c'est ce réglage."),
            [
                Machine(Policies + "Edge", "DiagnosticData", 0),
                Machine(Policies + "Edge", "PersonalizationReportingEnabled", 0)
            ])
    ];
}
