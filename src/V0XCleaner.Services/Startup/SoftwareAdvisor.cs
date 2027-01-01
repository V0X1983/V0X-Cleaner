namespace V0XCleaner.Services.Startup;

/// <summary>
/// Explications affichées dans les infobulles du Désinstalleur, des mises à jour et de l'Optimiseur.
/// Comme <see cref="StartupAdvisor"/> : liste écrite à la main, et un élément inconnu n'est jamais présenté comme superflu.
/// </summary>
public static class SoftwareAdvisor
{
    private enum Kind { Component, Hardware, Security, Optional }

    // L'ordre compte : la première ligne dont un mot figure dans le nom l'emporte.
    private static readonly (string[] Words, Kind Kind, string Purpose)[] Programs =
    [
        (["Visual C++"], Kind.Component, "Bibliothèques Microsoft dont beaucoup de jeux et de logiciels ont besoin pour démarrer."),
        (["XNA Framework"], Kind.Component, "Bibliothèques Microsoft utilisées par certains jeux."),
        (["WebView2"], Kind.Component, "Moteur d'affichage Web utilisé à l'intérieur de nombreuses applications."),
        ([".NET SDK", "Windows Software Development Kit", "Windows SDK"], Kind.Optional, "Outils pour créer des logiciels. Utile seulement si vous programmez."),
        ([".NET", "WindowsAppRuntime", "WinAppRuntime"], Kind.Component, "Composant Microsoft nécessaire à certaines applications."),
        (["DesktopAppInstaller", "Winget"], Kind.Component, "Installateur d'applications de Windows (winget)."),
        (["WindowsStore", "StorePurchaseApp"], Kind.Component, "Le Microsoft Store et ses achats."),
        (["SecHealthUI"], Kind.Security, "La fenêtre « Sécurité Windows »."),
        (["VideoExtension", "ImageExtension", "MediaExtensions"], Kind.Component, "Permet à Windows de lire un format de photo ou de vidéo."),
        (["LanguageExperiencePack", "Ink.Handwriting"], Kind.Component, "Fichiers de langue ou d'écriture de Windows."),
        (["Application Compatibility", "ApplicationCompatibility"], Kind.Component, "Aide d'anciens logiciels à fonctionner sur ce Windows."),
        (["GameInput"], Kind.Component, "Composant Microsoft pour les manettes et périphériques de jeu."),
        (["Xbox Service"], Kind.Hardware, "Gère les réglages des manettes, volants, claviers et souris de jeu."),
        (["Xbox", "GamingApp", "GamingServices", "GamingOverlay"], Kind.Optional, "Fonctions de jeu Xbox de Windows (boutique, barre de jeu, connexion)."),
        (["PhysX"], Kind.Component, "Bibliothèque NVIDIA de physique utilisée par certains jeux."),
        (["NVIDIA Pilote graphique", "NVIDIA Graphics Driver"], Kind.Hardware, "Pilote de la carte graphique NVIDIA."),
        (["NVIDIA Pilote audio", "NVIDIA HD Audio"], Kind.Hardware, "Envoie le son par le câble HDMI ou DisplayPort."),
        (["NVIDIAControlPanel", "NVIDIA Control Panel"], Kind.Hardware, "Panneau de réglages de la carte graphique NVIDIA."),
        (["NVIDIA App", "GeForce Experience"], Kind.Optional, "Application NVIDIA : mises à jour du pilote, superposition et enregistrement en jeu."),
        (["FrameView"], Kind.Optional, "Outil NVIDIA qui mesure les images par seconde."),
        (["WinUSB Driver"], Kind.Hardware, "Pilote USB d'un périphérique."),
        (["Realtek", "Chipset", "Intel(R)", "AMD Software"], Kind.Hardware, "Pilote ou logiciel d'un composant du PC."),
        (["Anti-Cheat", "AntiCheat"], Kind.Component, "Antitriche exigé par certains jeux en ligne."),
        (["Turtle Beach"], Kind.Optional, "Réglages des casques et accessoires Turtle Beach."),
        (["Logi Download"], Kind.Optional, "Propose d'installer les logiciels de vos appareils Logitech."),
        (["TavernWorker"], Kind.Optional, "Composant du jeu Dark and Darker."),
        (["SystemInfo"], Kind.Optional, "Lit les caractéristiques du PC pour les tests de performance comme 3DMark."),
        (["Python Launcher", "Python"], Kind.Optional, "Python, un langage de programmation. Certains outils en ont besoin."),
        (["Deno"], Kind.Optional, "Deno, un outil pour exécuter du JavaScript. Certains logiciels s'en servent."),
        (["Git"], Kind.Optional, "Git, un outil qui suit les versions de code, pour les programmeurs."),
        (["Inno Setup"], Kind.Optional, "Outil qui fabrique des installateurs de logiciels."),
        (["Android Studio"], Kind.Optional, "Outils pour créer des applications Android."),
        (["FFmpeg"], Kind.Optional, "Outil de conversion audio et vidéo, parfois utilisé par d'autres logiciels."),
        (["FreeCAD"], Kind.Optional, "Logiciel de dessin 3D technique."),
        (["AnycubicSlicer", "Anycubic Slicer"], Kind.Optional, "Prépare les modèles pour une imprimante 3D Anycubic."),
        (["VRoid"], Kind.Optional, "Création de personnages 3D."),
        (["Blacksmith", "Bionic", "Wan2GP"], Kind.Optional, "Outil installé par vous ou par un autre logiciel."),
        (["OBS Studio"], Kind.Optional, "Enregistrement et diffusion en direct."),
        (["TikTok LIVE"], Kind.Optional, "Diffusion en direct sur TikTok."),
        (["VLC"], Kind.Optional, "Lecteur audio et vidéo."),
        (["V0X Cleaner"], Kind.Optional, "Ce logiciel."),
        (["Microsoft Edge", "Google Chrome", "Brave", "Firefox", "Opera"], Kind.Optional, "Navigateur Web."),
        (["Discord"], Kind.Optional, "Messagerie et discussions vocales."),
        (["Steam", "Epic Games", "Battle.net", "Ubisoft Connect", "EA app", "GOG Galaxy"], Kind.Optional, "Lanceur et magasin de jeux. Le désinstaller peut retirer l'accès aux jeux qui en dépendent."),
        (["ARC Raiders", "Dark and Darker", "Diablo", "LEGO", "Roblox"], Kind.Optional, "Un jeu."),
        (["WindowsCalculator"], Kind.Optional, "La calculatrice de Windows."),
        (["WindowsNotepad"], Kind.Optional, "Le Bloc-notes."),
        (["WindowsCamera"], Kind.Optional, "L'application Caméra."),
        (["Windows.Photos"], Kind.Optional, "L'application Photos."),
        (["Paint"], Kind.Optional, "Le logiciel de dessin Paint."),
        (["ScreenSketch"], Kind.Optional, "L'Outil Capture d'écran."),
        (["WindowsTerminal"], Kind.Optional, "Le Terminal de Windows."),
        (["CrossDevice"], Kind.Optional, "Lien entre ce PC et votre téléphone."),
        (["MicrosoftEdge"], Kind.Component, "Le navigateur Edge, dont Windows se sert aussi pour certaines fenêtres."),
        (["Claude"], Kind.Optional, "L'application Claude, un assistant d'intelligence artificielle.")
    ];

    private static (Kind Kind, string Purpose)? Find(string name)
    {
        foreach (var (words, kind, purpose) in Programs)
        {
            if (words.Any(word => ContainsWord(name, word)))
            {
                return (kind, purpose);
            }
        }

        return null;
    }

    // Mot entier seulement au début : « Git » ne doit pas reconnaître « Digital ».
    private static bool ContainsWord(string name, string word)
    {
        for (var i = name.IndexOf(word, StringComparison.OrdinalIgnoreCase); i >= 0;
             i = name.IndexOf(word, i + 1, StringComparison.OrdinalIgnoreCase))
        {
            var startsWord = i == 0 || !char.IsLetter(name[i - 1]) || (char.IsLower(name[i - 1]) && char.IsUpper(name[i])) || !char.IsLetter(word[0]);
            var end = i + word.Length;
            var endsWord = end == name.Length || !char.IsLower(name[end]) || !char.IsLetter(word[^1]);
            if (startsWord && endsWord)
            {
                return true;
            }
        }

        return false;
    }

    private static StartupAdvice Unknown(string what, string advice, string name, string? publisher = null) => new(
        string.IsNullOrWhiteSpace(publisher) ? $"{what} non reconnu par V0X Cleaner." : $"{what} non reconnu par V0X Cleaner. Éditeur : {publisher.Trim()}.",
        advice,
        name);

    /// <summary>Désinstalleur : peut-on retirer ce programme ?</summary>
    public static StartupAdvice DescribeProgram(string name, string? publisher = null) => Find(name) switch
    {
        (Kind.Component, var purpose) => new(purpose, "Mieux vaut le garder : d'autres logiciels en dépendent souvent, sans le dire."),
        (Kind.Hardware, var purpose) => new(purpose, "Gardez-le tant que vous utilisez ce matériel."),
        (Kind.Security, var purpose) => new(purpose, "Gardez-le : il fait partie de la protection de Windows."),
        (Kind.Optional, var purpose) => new(purpose, "Oui, si vous ne vous en servez plus."),
        _ when IsWindowsPart(name) => new("Composant intégré à Windows.", "Gardez-le : Windows s'en sert, même si vous ne le voyez pas."),
        _ => Unknown("Programme", "Ne le désinstallez pas avant de savoir à quoi il sert.", name, publisher)
    };

    // Identifiants de paquets du système (« Microsoft.Windows.LockApp ») et composants désignés par un code.
    private static bool IsWindowsPart(string name) =>
        name.StartsWith("Composant Windows (", StringComparison.OrdinalIgnoreCase)
        || (!name.Contains(' ') && new[] { "Microsoft.", "MicrosoftWindows.", "Windows." }
            .Any(prefix => name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)));

    /// <summary>Mise à jour de logiciels : faut-il installer cette mise à jour ?</summary>
    public static StartupAdvice DescribeUpdate(string name) => Find(name) switch
    {
        (Kind.Hardware, var purpose) => new(purpose, "Conseillé. Si tout fonctionne bien, rien ne presse ; créez un point de restauration avant."),
        ({ }, var purpose) => new(purpose, "Conseillé : les mises à jour corrigent des failles et des bogues. Pas obligatoire tout de suite."),
        _ => Unknown("Logiciel", "Les mises à jour sont généralement conseillées, mais vérifiez d'abord ce qu'est ce logiciel.", name)
    };

    /// <summary>Mise à jour de pilotes : à quoi sert le matériel de cette catégorie ?</summary>
    /// <param name="title">Nom du pilote ou de l'appareil.</param>
    /// <param name="deviceClass">Catégorie donnée par Windows (« DISPLAY », « Net »...).</param>
    /// <param name="isUpdate">Vrai pour une mise à jour proposée, faux pour un pilote déjà installé.</param>
    public static StartupAdvice DescribeDriver(string title, string deviceClass, bool isUpdate)
    {
        var purpose = deviceClass.ToUpperInvariant() switch
        {
            "DISPLAY" => "Pilote graphique : affichage à l'écran et jeux.",
            "MEDIA" or "AUDIOENDPOINT" or "AUDIOPROCESSINGOBJECT" or "SOUND" => "Pilote audio : haut-parleurs, casque, micro.",
            "NET" or "NETWORK" or "NETWORKING" => "Pilote réseau : connexion Internet, Wi-Fi ou câble.",
            "BLUETOOTH" => "Pilote Bluetooth : appareils sans fil.",
            "SYSTEM" => "Pilote de la carte mère ou d'un composant interne.",
            "USB" => "Pilote des ports et contrôleurs USB.",
            "HIDCLASS" or "KEYBOARD" or "MOUSE" => "Pilote de clavier, souris ou manette.",
            "PRINTER" or "PRINTQUEUE" => "Pilote d'imprimante.",
            "MONITOR" => "Pilote d'écran.",
            "CAMERA" or "IMAGE" => "Pilote de caméra ou de numériseur.",
            "DISKDRIVE" or "SCSIADAPTER" or "HDC" or "VOLUME" => "Pilote de stockage : disques et contrôleurs.",
            "FIRMWARE" => "Micrologiciel : le programme interne d'un composant.",
            "SOFTWARECOMPONENT" or "SOFTWAREDEVICE" or "EXTENSION" => "Complément logiciel d'un pilote.",
            "PROCESSOR" => "Pilote du processeur.",
            // Windows Update range souvent tout dans « OtherHardware » : le titre renseigne alors mieux.
            _ when ContainsWord(title, "Bluetooth") => "Pilote Bluetooth : appareils sans fil.",
            _ when ContainsWord(title, "AndroidUsbDeviceClass") => "Pilote pour brancher un téléphone ou une tablette Android en USB.",
            _ when ContainsWord(title, "Ports") => "Pilote de ports de communication (série ou USB).",
            _ => "Pilote d'un appareil ou d'une fonction du PC."
        };

        if (!isUpdate)
        {
            return new(purpose, "Oui : un pilote installé fait fonctionner son appareil. N'y touchez pas.");
        }

        var advice = deviceClass.Equals("FIRMWARE", StringComparison.OrdinalIgnoreCase)
            ? "Pas obligatoire. Installez-la seulement sur un PC branché au courant, sans l'éteindre pendant l'opération."
            : "Pas obligatoire si l'appareil fonctionne bien. Sinon, créez un point de restauration avant de l'installer.";
        return new(purpose, advice, title);
    }

    private static readonly Dictionary<string, (string Purpose, string Advice)> Processes = new(StringComparer.OrdinalIgnoreCase)
    {
        ["explorer"] = ("L'Explorateur Windows : bureau, barre des tâches et dossiers.", "Non : le bureau se figerait."),
        ["dwm"] = ("Dessine les fenêtres à l'écran.", "Non : l'affichage se figerait."),
        ["csrss"] = ("Composant vital de Windows.", "Non, jamais."),
        ["svchost"] = ("Héberge des services de Windows.", "Non : des fonctions de Windows s'arrêteraient."),
        ["MsMpEng"] = ("L'antivirus Microsoft Defender.", "Non : le PC doit rester protégé."),
        ["RuntimeBroker"] = ("Contrôle les autorisations des applications du Store.", "Mieux vaut ne pas y toucher."),
        ["SearchHost"] = ("La recherche de Windows.", "Possible, mais la recherche ne répondra plus tant qu'il dort."),
        ["StartMenuExperienceHost"] = ("Le menu Démarrer.", "Non : le menu Démarrer ne s'ouvrirait plus."),
        ["ShellExperienceHost"] = ("Des éléments de l'interface de Windows.", "Non, mieux vaut ne pas y toucher."),
        ["ShellHost"] = ("Des éléments de l'interface de Windows.", "Non, mieux vaut ne pas y toucher."),
        ["TextInputHost"] = ("La saisie de texte et le clavier visuel.", "Non : la saisie pourrait ne plus répondre."),
        ["TabTip"] = ("Le clavier tactile.", "Mieux vaut ne pas y toucher."),
        ["msedgewebview2"] = ("Affiche des pages Web à l'intérieur d'une autre application.", "Possible, mais l'application qui l'utilise se figera."),
        ["steamwebhelper"] = ("Affiche l'interface de Steam.", "Oui, si vous ne jouez pas : Steam se figera tant qu'il dort."),
        ["NVDisplay.Container"] = ("Accompagne le pilote d'affichage NVIDIA.", "Non, mieux vaut ne pas y toucher."),
        ["nvcontainer"] = ("Fonctions NVIDIA en arrière-plan.", "Mieux vaut ne pas y toucher."),
        ["dotnet"] = ("Outil .NET de Microsoft, utilisé par des logiciels et des programmeurs.", "Mieux vaut ne pas y toucher : un logiciel s'en sert en ce moment."),
        ["VBCSCompiler"] = ("Compilateur .NET, lancé quand on fabrique un logiciel.", "Oui, si vous ne compilez rien."),
        ["CrossDeviceService"] = ("Lien entre ce PC et votre téléphone.", "Oui, si vous n'utilisez pas ce lien."),
        ["AnycubicSlicerNext"] = ("Prépare les modèles pour une imprimante 3D Anycubic.", "Oui, si aucune préparation n'est en cours."),
        ["claude"] = ("L'application Claude.", "Oui, si vous ne vous en servez pas."),
        ["WindowsTerminal"] = ("Le Terminal de Windows.", "Oui, sauf si une commande est en cours."),
        ["powershell"] = ("PowerShell, l'invite de commandes avancée.", "Oui, sauf si une commande est en cours.")
    };

    /// <summary>Optimiseur : peut-on mettre ce processus en veille ?</summary>
    public static StartupAdvice DescribeProcess(string name)
    {
        if (Processes.TryGetValue(name, out var known))
        {
            return new(known.Purpose, known.Advice);
        }

        var startup = StartupAdvisor.Describe(name + ".exe", string.Empty, string.Empty);
        return startup.SearchTerm is null
            ? new(startup.Purpose, "Oui, si vous ne vous en servez pas maintenant. Il reprend quand vous le réactivez.")
            : Unknown("Processus", "Dans le doute, ne le mettez pas en veille.", name + ".exe");
    }
}
