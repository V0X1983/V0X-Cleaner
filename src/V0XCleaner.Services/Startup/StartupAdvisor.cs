namespace V0XCleaner.Services.Startup;

/// <summary>Explication d'un programme de démarrage, affichée dans l'infobulle de la page Démarrage.</summary>
/// <param name="Purpose">Ce que c'est et à quoi ça sert.</param>
/// <param name="Advice">Réponse à « est-ce obligatoire ? ».</param>
/// <param name="SearchTerm">Nom à chercher sur le Web ; renseigné seulement pour un programme ou un service non reconnu.</param>
public sealed record StartupAdvice(string Purpose, string Advice, string? SearchTerm = null)
{
    /// <summary>Vrai pour un programme reconnu dont on peut se passer au démarrage.</summary>
    public bool IsOptional => Advice.StartsWith("Non, facultatif", StringComparison.Ordinal);

    /// <summary>Adresse de la recherche : seul le nom est transmis, jamais le chemin du fichier.</summary>
    public Uri? SearchUri => SearchTerm is null
        ? null
        : new Uri("https://www.google.com/search?q=" + Uri.EscapeDataString($"{SearchTerm} Windows à quoi ça sert"));
}

/// <summary>
/// Explications des programmes de démarrage courants, reconnus d'après le nom du fichier lancé.
/// Un programme inconnu n'est jamais présenté comme facultatif.
/// </summary>
public static class StartupAdvisor
{
    private const string Optional = "Non, facultatif. ";
    private const string Keep = "Pas obligatoire pour Windows, mais il est conseillé de le laisser activé. ";

    private static readonly Dictionary<string, StartupAdvice> ByFileName = new(StringComparer.OrdinalIgnoreCase)
    {
        ["SecurityHealthSystray.exe"] = new("Icône « Sécurité Windows » près de l'horloge : elle signale les alertes de protection.",
            Keep + "La désactiver enlève l'icône, pas l'antivirus."),
        ["OneDrive.exe"] = new("Microsoft OneDrive : synchronise vos fichiers avec le nuage.",
            Optional + "Désactivé, vos fichiers ne se synchronisent plus tant que vous n'ouvrez pas OneDrive."),
        ["msedge.exe"] = new("Microsoft Edge : lancé en arrière-plan pour s'ouvrir plus vite.",
            Optional + "Edge fonctionne normalement quand vous l'ouvrez."),
        ["BraveUpdateCore.exe"] = new("Mise à jour du navigateur Brave.",
            Keep + "Désactivé, Brave peut tarder à recevoir ses correctifs de sécurité."),
        ["GoogleUpdate.exe"] = new("Mise à jour des logiciels Google (dont Chrome).",
            Keep + "Désactivé, les correctifs de sécurité peuvent tarder."),
        ["Discord.exe"] = new("Discord : messagerie et discussions vocales.",
            Optional + "Vous pouvez l'ouvrir vous-même quand vous en avez besoin."),
        ["steam.exe"] = new("Steam : magasin et lanceur de jeux.",
            Optional + "Il s'ouvre quand vous lancez un jeu Steam."),
        ["EpicGamesLauncher.exe"] = new("Epic Games Launcher : magasin et lanceur de jeux.",
            Optional + "Ouvrez-le quand vous voulez jouer."),
        ["RobloxPlayerBeta.exe"] = new("Roblox : reste prêt près de l'horloge pour ouvrir les jeux plus vite.",
            Optional + "Roblox fonctionne sans démarrer avec Windows."),
        ["Jellyfin.Windows.Tray.exe"] = new("Icône du serveur multimédia Jellyfin.",
            "Ça dépend. Selon l'installation, c'est elle qui démarre le serveur : laissez-la activée si d'autres appareils regardent vos vidéos."),
        ["logi_download_assistant.exe"] = new("Assistant Logitech : propose d'installer les logiciels de vos appareils Logitech.",
            Optional + "La souris et le clavier fonctionnent sans lui."),
        ["Spotify.exe"] = new("Spotify : musique en continu.", Optional + "Ouvrez-le quand vous voulez écouter."),
        ["ms-teams.exe"] = new("Microsoft Teams : messagerie et réunions.",
            Optional + "Désactivé, vous ne recevez les appels qu'une fois Teams ouvert."),
        ["Dropbox.exe"] = new("Dropbox : synchronise vos fichiers avec le nuage.",
            Optional + "Désactivé, la synchronisation attend que vous ouvriez Dropbox."),
        ["GoogleDriveFS.exe"] = new("Google Drive : synchronise vos fichiers avec le nuage.",
            Optional + "Désactivé, la synchronisation attend que vous ouvriez Google Drive."),
        ["RtkAudUService64.exe"] = new("Service audio Realtek : réglages du son et détection des prises.",
            Keep + "Désactivé, certaines fonctions audio peuvent manquer."),
        ["Skype.exe"] = new("Skype : appels et messagerie.",
            "Non, facultatif. Ouvrez-le quand vous en avez besoin."),
        ["Teams.exe"] = new("Microsoft Teams (ancienne version) : messagerie et réunions.",
            "Non, facultatif. Ouvrez-le quand vous en avez besoin."),
        ["Zoom.exe"] = new("Zoom : réunions vidéo.",
            "Non, facultatif. Ouvrez-le quand vous en avez besoin."),
        ["slack.exe"] = new("Slack : messagerie de travail.",
            "Non, facultatif. Ouvrez-le quand vous en avez besoin."),
        ["WhatsApp.exe"] = new("WhatsApp : messagerie.",
            "Non, facultatif. Désactivé, les messages arrivent seulement quand l'application est ouverte."),
        ["Telegram.exe"] = new("Telegram : messagerie.",
            "Non, facultatif. Désactivé, les messages arrivent seulement quand l'application est ouverte."),
        ["Signal.exe"] = new("Signal : messagerie chiffrée.",
            "Non, facultatif. Désactivé, les messages arrivent seulement quand l'application est ouverte."),
        ["iCloudServices.exe"] = new("Apple iCloud : synchronise photos et fichiers avec vos appareils Apple.",
            "Non, facultatif. Désactivé, la synchronisation attend que vous ouvriez le logiciel."),
        ["MEGAsync.exe"] = new("MEGA : synchronise vos fichiers avec le nuage.",
            "Non, facultatif. Désactivé, la synchronisation attend que vous ouvriez le logiciel."),
        ["pCloud.exe"] = new("pCloud : synchronise vos fichiers avec le nuage.",
            "Non, facultatif. Désactivé, la synchronisation attend que vous ouvriez le logiciel."),
        ["Battle.net.exe"] = new("Battle.net : lanceur des jeux Blizzard.",
            "Non, facultatif. Ouvrez-le quand vous en avez besoin."),
        ["upc.exe"] = new("Ubisoft Connect : lanceur des jeux Ubisoft.",
            "Non, facultatif. Ouvrez-le quand vous en avez besoin."),
        ["EADesktop.exe"] = new("EA app : lanceur des jeux Electronic Arts.",
            "Non, facultatif. Ouvrez-le quand vous en avez besoin."),
        ["EALauncher.exe"] = new("EA app : lanceur des jeux Electronic Arts.",
            "Non, facultatif. Ouvrez-le quand vous en avez besoin."),
        ["GalaxyClient.exe"] = new("GOG Galaxy : lanceur de jeux.",
            "Non, facultatif. Ouvrez-le quand vous en avez besoin."),
        ["RiotClientServices.exe"] = new("Riot Client : lanceur des jeux Riot (League of Legends, Valorant).",
            "Non, facultatif. Ouvrez-le quand vous en avez besoin."),
        ["brave.exe"] = new("Brave : navigateur Web, lancé à l'ouverture de session.",
            "Non, facultatif. Ouvrez-le quand vous en avez besoin."),
        ["chrome.exe"] = new("Google Chrome : navigateur Web, lancé à l'ouverture de session ou en arrière-plan.",
            "Non, facultatif. Ouvrez-le quand vous en avez besoin."),
        ["firefox.exe"] = new("Mozilla Firefox : navigateur Web.",
            "Non, facultatif. Ouvrez-le quand vous en avez besoin."),
        ["opera.exe"] = new("Opera : navigateur Web.",
            "Non, facultatif. Ouvrez-le quand vous en avez besoin."),
        ["MicrosoftEdgeUpdate.exe"] = new("Mise à jour de Microsoft Edge.",
            "Pas obligatoire pour Windows, mais il est conseillé de le laisser activé. Désactivé, les mises à jour et correctifs de sécurité peuvent tarder."),
        ["jusched.exe"] = new("Vérification des mises à jour de Java.",
            "Pas obligatoire pour Windows, mais il est conseillé de le laisser activé. Désactivé, les mises à jour et correctifs de sécurité peuvent tarder."),
        ["AdobeARM.exe"] = new("Mise à jour d'Adobe Acrobat Reader.",
            "Pas obligatoire pour Windows, mais il est conseillé de le laisser activé. Désactivé, les mises à jour et correctifs de sécurité peuvent tarder."),
        ["lghub.exe"] = new("Logitech G HUB : réglages des souris, claviers et casques de jeu Logitech.",
            "Gardez-le si vous utilisez ce matériel : désactivé, certains réglages ne s'appliquent plus."),
        ["lghub_system_tray.exe"] = new("Logitech G HUB : réglages des souris, claviers et casques de jeu Logitech.",
            "Gardez-le si vous utilisez ce matériel : désactivé, certains réglages ne s'appliquent plus."),
        ["LogiOptions.exe"] = new("Logitech Options : boutons et gestes des souris et claviers Logitech.",
            "Gardez-le si vous utilisez ce matériel : désactivé, certains réglages ne s'appliquent plus."),
        ["LogiOptionsMgr.exe"] = new("Logitech Options : boutons et gestes des souris et claviers Logitech.",
            "Gardez-le si vous utilisez ce matériel : désactivé, certains réglages ne s'appliquent plus."),
        ["iCUE.exe"] = new("Corsair iCUE : éclairage et réglages du matériel Corsair.",
            "Gardez-le si vous utilisez ce matériel : désactivé, certains réglages ne s'appliquent plus."),
        ["Razer Synapse 3.exe"] = new("Razer Synapse : réglages du matériel Razer.",
            "Gardez-le si vous utilisez ce matériel : désactivé, certains réglages ne s'appliquent plus."),
        ["SteelSeriesGG.exe"] = new("SteelSeries GG : réglages du matériel SteelSeries.",
            "Gardez-le si vous utilisez ce matériel : désactivé, certains réglages ne s'appliquent plus."),
        ["NZXT CAM.exe"] = new("NZXT CAM : surveillance et réglages du refroidissement et de l'éclairage.",
            "Ça dépend. Gardez-le si vos ventilateurs ou votre refroidissement sont réglés par ce logiciel."),
        ["MSIAfterburner.exe"] = new("MSI Afterburner : réglage et surveillance de la carte graphique.",
            "Non, facultatif. Désactivé, vos réglages de carte graphique ne sont plus appliqués."),
        ["RAVCpl64.exe"] = new("Panneau audio Realtek : réglages du son.",
            "Pas obligatoire pour Windows, mais il est conseillé de le laisser activé. Désactivé, certaines fonctions audio peuvent manquer."),
        ["igfxtray.exe"] = new("Icône des réglages graphiques Intel.",
            "Non, facultatif. L'affichage fonctionne sans elle."),
        ["iTunesHelper.exe"] = new("Détecte le branchement d'un iPhone ou d'un iPad pour iTunes.",
            "Non, facultatif. iTunes fonctionne sans lui."),
        ["CCleaner64.exe"] = new("CCleaner : nettoyage et surveillance en arrière-plan.",
            "Non, facultatif. Ouvrez-le quand vous en avez besoin."),
        ["obs64.exe"] = new("OBS Studio : enregistrement et diffusion en direct.",
            "Non, facultatif. Ouvrez-le quand vous en avez besoin."),
        ["qbittorrent.exe"] = new("qBittorrent : téléchargement de fichiers en pair à pair.",
            "Non, facultatif. Désactivé, les téléchargements reprennent à l'ouverture du logiciel."),
        ["vlc.exe"] = new("VLC : lecteur audio et vidéo.",
            "Non, facultatif. Ouvrez-le quand vous en avez besoin."),
        ["wallpaper64.exe"] = new("Wallpaper Engine : fonds d'écran animés.",
            "Non, facultatif. Désactivé, le fond animé ne s'affiche plus."),
        ["PowerToys.exe"] = new("Microsoft PowerToys : outils et raccourcis supplémentaires.",
            "Non, facultatif. Désactivé, ses raccourcis ne fonctionnent plus tant qu'il n'est pas ouvert."),
        ["Greenshot.exe"] = new("Greenshot : captures d'écran.",
            "Non, facultatif. Désactivé, ses raccourcis de capture ne fonctionnent plus."),
        ["ShareX.exe"] = new("ShareX : captures et enregistrements d'écran.",
            "Non, facultatif. Désactivé, ses raccourcis de capture ne fonctionnent plus."),
        ["Everything.exe"] = new("Everything : recherche rapide de fichiers.",
            "Non, facultatif. Ouvrez-le quand vous en avez besoin."),
        ["AnyDesk.exe"] = new("AnyDesk : contrôle du PC à distance.",
            "Ça dépend. Si vous ne vous en servez pas, ou si quelqu'un vous l'a fait installer au téléphone, désactivez-le et désinstallez-le."),
        ["TeamViewer.exe"] = new("TeamViewer : contrôle du PC à distance.",
            "Ça dépend. Si vous ne vous en servez pas, ou si quelqu'un vous l'a fait installer au téléphone, désactivez-le et désinstallez-le."),
        ["V0XCleaner.exe"] = new("V0X Cleaner : ce logiciel.", Optional + "Utile seulement pour la surveillance en arrière-plan.")
    };

    /// <summary>Tâches de Windows déclenchées à l'ouverture de session, reconnues d'après leur nom.</summary>
    private static readonly Dictionary<string, StartupAdvice> WindowsTasks = new(StringComparer.OrdinalIgnoreCase)
    {
        ["AD RMS Rights Policy Template Management (Automated)"] = new("Met à jour en silence les modèles de protection des documents d'entreprise (droits de lecture, de copie).",
            "Sert surtout en entreprise. Sur un PC personnel elle ne fait presque rien : inutile d'y toucher. Désactivée, des documents protégés du travail pourraient mal s'ouvrir."),
        ["AD RMS Rights Policy Template Management (Manual)"] = new("Même mise à jour des modèles de protection de documents, mais lancée à la demande et pouvant demander votre mot de passe.",
            "Sert surtout en entreprise. Sur un PC personnel elle ne fait presque rien : inutile d'y toucher."),
        ["Pre-staged app cleanup"] = new("Nettoie les applications du Microsoft Store préparées à l'avance mais jamais installées pour un compte.",
            "Laissez-la activée. Désactivée, des fichiers inutiles peuvent rester sur le disque."),
        ["UserTask"] = new("Gère vos certificats : les preuves d'identité numériques utilisées par certains sites, réseaux et logiciels.",
            "Laissez-la activée. Désactivée, des certificats peuvent expirer sans être renouvelés."),
        ["Device User"] = new("Recense le matériel et la configuration du PC et transmet ces informations à Microsoft, pour juger de la compatibilité des mises à jour.",
            "Pas indispensable au fonctionnement du PC, mais elle aide Windows Update. Le mieux est de la laisser."),
        ["DirectXDatabaseUpdater"] = new("Met à jour la liste de réglages que DirectX applique à certains jeux et logiciels graphiques.",
            "Laissez-la activée. Désactivée, un jeu peut ne pas profiter d'un correctif d'affichage."),
        ["Microsoft-Windows-DiskDiagnosticResolver"] = new("Vous avertit quand un disque dur annonce une panne prochaine.",
            "Gardez-la absolument : désactivée, vous pourriez perdre des fichiers sans avoir été prévenu."),
        ["Monitoring"] = new("Surveille les correctifs de sécurité appliqués sans redémarrer le PC (« hotpatch »).",
            "Laissez-la activée. Elle accompagne les mises à jour de Windows."),
        ["Synchronize Language Settings"] = new("Reprend vos préférences de langue depuis vos autres appareils Windows.",
            "Pas indispensable. Sans elle, les langues ne suivent plus d'un appareil à l'autre."),
        ["Installation"] = new("Installe les fichiers de langue correspondant à vos langues préférées.",
            "Laissez-la activée. Désactivée, des menus ou le correcteur peuvent manquer dans une langue."),
        ["ReconcileLanguageResources"] = new("Vérifie que les langues installées correspondent à votre liste et complète ce qui manque.",
            "Laissez-la activée. Elle répare les traductions manquantes."),
        ["Logon"] = new("Applique à l'ouverture de session les paquets de configuration préparés pour le PC (écoles, entreprises, fabricants).",
            "Sert surtout en entreprise. Sur un PC personnel elle ne fait presque rien : inutile d'y toucher."),
        ["AutomaticOfflineMemoryDiagnostic"] = new("Programme un test de la mémoire vive quand Windows détecte des erreurs.",
            "Gardez-la : elle aide à trouver une barrette de mémoire défectueuse."),
        ["SystemSoundsService"] = new("Joue les sons de Windows (notifications, erreurs, branchement d'un appareil).",
            "Laissez-la activée. Désactivée, ces sons disparaissent."),
        ["NcsiIdentifyUserProxies"] = new("Détecte un serveur proxy pour que Windows sache si l'accès à Internet fonctionne.",
            "Laissez-la activée. Désactivée, l'icône réseau peut afficher « pas d'Internet » à tort sur certains réseaux."),
        ["Logon Synchronization"] = new("Synchronise les « fichiers hors connexion » : des copies de dossiers réseau utilisables sans le réseau.",
            "Sert surtout en entreprise. Sur un PC personnel elle ne fait presque rien : inutile d'y toucher."),
        ["Device Install Reboot Required"] = new("Vous prévient qu'il faut redémarrer pour terminer l'installation d'un matériel.",
            "Laissez-la activée. Désactivée, un appareil peut rester mal installé sans que vous le sachiez."),
        ["SvcRestartTaskLogon"] = new("Relance le service qui vérifie l'activation et les licences de Windows.",
            "Gardez-la : la désactiver peut causer des messages d'activation de Windows."),
        ["MsCtfMonitor"] = new("Fait fonctionner la saisie de texte : claviers, langues, clavier visuel et dictée.",
            "Gardez-la absolument : désactivée, vous pourriez ne plus pouvoir écrire dans certaines applications."),
        ["Calibration Loader"] = new("Applique le réglage des couleurs de votre écran.",
            "Laissez-la activée. Désactivée, les couleurs d'un écran calibré ne sont plus corrigées."),
        ["CacheTask"] = new("Entretient la mémoire cache Internet utilisée par Windows et plusieurs applications.",
            "Laissez-la activée. Désactivée, certaines applications peuvent mal se connecter ou ralentir."),
        ["Work Folders Logon Synchronization"] = new("Synchronise les « Dossiers de travail » d'une entreprise à l'ouverture de session.",
            "Sert surtout en entreprise. Sur un PC personnel elle ne fait presque rien : inutile d'y toucher."),
        ["Work Folders Maintenance Work"] = new("Entretient la synchronisation des « Dossiers de travail » d'une entreprise.",
            "Sert surtout en entreprise. Sur un PC personnel elle ne fait presque rien : inutile d'y toucher."),
        ["Automatic-Device-Join"] = new("Inscrit le PC auprès d'une entreprise ou d'une école, s'il appartient à son réseau.",
            "Sert surtout en entreprise. Sur un PC personnel elle ne fait presque rien : inutile d'y toucher."),
        ["Recovery-Check"] = new("Vérifie si l'inscription du PC auprès d'une entreprise ou d'une école doit être réparée.",
            "Sert surtout en entreprise. Sur un PC personnel elle ne fait presque rien : inutile d'y toucher."),
    };

    /// <summary>Services Windows de logiciels courants, reconnus d'après leur nom interne.</summary>
    private static readonly Dictionary<string, StartupAdvice> Services = new(StringComparer.OrdinalIgnoreCase)
    {
        ["AsusUpdateCheck"] = new("Vérifie s'il existe des mises à jour pour les logiciels ou le matériel Asus.",
            "Non, facultatif. Sans lui, il faut chercher les mises à jour Asus vous-même."),
        ["battlenet_helpersvc"] = new("Aide Battle.net à installer les mises à jour des jeux Blizzard.",
            "Gardez-le si vous jouez aux jeux Blizzard ; il ne démarre qu'au besoin."),
        ["CoworkVMService"] = new("Fait fonctionner la fonction Cowork de l'application Claude.",
            "Non, facultatif. Désactivé, Cowork ne fonctionne plus."),
        ["Denuvo Anti-Cheat Update Service"] = new("Met à jour l'antitriche Denuvo utilisé par certains jeux.",
            "Gardez-le si vous jouez : il démarre seulement quand un jeu en a besoin. Désactivé, des jeux en ligne peuvent refuser de se lancer."),
        ["DiscordSystemHelper"] = new("Donne à Discord les droits administrateur pour certaines de ses fonctions.",
            "Non, facultatif. Certaines fonctions de Discord peuvent ne plus marcher."),
        ["EasyAntiCheat_EOS"] = new("Antitriche Easy Anti-Cheat des jeux en ligne (dont plusieurs chez Epic).",
            "Gardez-le si vous jouez : il démarre seulement quand un jeu en a besoin. Désactivé, des jeux en ligne peuvent refuser de se lancer."),
        ["Elytra.Service"] = new("Gère l'antitriche Elytra utilisé par certains jeux.",
            "Gardez-le si vous jouez : il démarre seulement quand un jeu en a besoin. Désactivé, des jeux en ligne peuvent refuser de se lancer."),
        ["Futuremark SystemInfo Service"] = new("Lit les caractéristiques du PC pour les tests de performance comme 3DMark.",
            "Non, facultatif. Utile seulement quand vous faites ces tests."),
        ["FvSvc"] = new("NVIDIA FrameView : mesure les images par seconde et la consommation de la carte graphique.",
            "Non, facultatif. Les jeux fonctionnent sans lui."),
        ["GoogleChromeElevationService"] = new("Protège les données chiffrées de Chrome et aide à le réparer.",
            "Gardez-le si vous utilisez Chrome : désactivé, vous pourriez perdre l'accès à des données enregistrées."),
        ["NvContainerLocalSystem"] = new("Fait tourner des fonctions NVIDIA (application NVIDIA, superposition en jeu).",
            "Conseillé de le garder. Désactivé, l'image reste affichée mais des fonctions NVIDIA disparaissent."),
        ["NVDisplay.ContainerLocalSystem"] = new("Accompagne le pilote d'affichage NVIDIA et son panneau de configuration.",
            "Gardez-le : désactivé, le panneau de configuration NVIDIA ne s'ouvre plus correctement."),
        ["ssh-agent"] = new("Garde en mémoire vos clés SSH, pour les connexions à des serveurs.",
            "Non, facultatif. Utile seulement si vous vous connectez en SSH avec des clés."),
        ["Steam Client Service"] = new("Permet à Steam d'installer et de mettre à jour les jeux.",
            "Gardez-le si vous utilisez Steam ; il ne démarre qu'au besoin."),
        ["UpcElevationService"] = new("Donne les droits nécessaires au lanceur Ubisoft pour installer des jeux.",
            "Gardez-le si vous jouez aux jeux Ubisoft ; il ne démarre qu'au besoin."),
        ["LiveStudioElevationService"] = new("Donne à TikTok LIVE Studio les droits dont il a besoin.",
            "Gardez-le si vous diffusez en direct sur TikTok ; sinon il est facultatif."),
        ["XboxService"] = new("Gère les réglages des manettes, volants, claviers et souris de jeu.",
            "Ça dépend : gardez-le si vous utilisez une manette ou un volant."),
    };

    /// <param name="name">Nom interne du service.</param>
    /// <param name="publisher">Éditeur du fichier du service ; vide si inconnu.</param>
    public static StartupAdvice DescribeService(string name, string publisher)
    {
        if (Services.TryGetValue(name, out var advice))
        {
            return advice;
        }

        // Le nom des services de mise à jour de Google contient leur numéro de version.
        if (name.StartsWith("GoogleUpdater", StringComparison.OrdinalIgnoreCase))
        {
            return new("Tient à jour les logiciels Google, dont Chrome.", "Pas obligatoire, mais conseillé : désactivé, les correctifs de sécurité de Google ne s'installent plus.");
        }

        return new(
            string.IsNullOrWhiteSpace(publisher)
                ? "Service non reconnu par V0X Cleaner."
                : $"Service non reconnu par V0X Cleaner. Éditeur inscrit dans le fichier : {publisher.Trim()}.",
            "Inconnu. En cas de doute, laissez-le activé ou cherchez son nom avant de le désactiver.",
            name);
    }

    /// <param name="filePath">Fichier lancé au démarrage.</param>
    /// <param name="command">Ligne de commande complète.</param>
    /// <param name="location">Emplacement de l'entrée (chemin de la tâche pour une tâche planifiée).</param>
    /// <param name="fileDescription">Description inscrite dans le fichier, si connue.</param>
    public static StartupAdvice Describe(string filePath, string command, string location, string? fileDescription = null)
    {
        if (location.StartsWith(@"\Microsoft\Windows\", StringComparison.OrdinalIgnoreCase))
        {
            var parts = location.Split('\\', StringSplitOptions.RemoveEmptyEntries);
            return WindowsTasks.TryGetValue(parts[^1], out var task)
                ? task
                : new($"Tâche interne de Windows, du groupe « {parts[^2]} ».",
                    "Laissez-la activée : Windows s'en sert pour son propre fonctionnement.");
        }

        // Lancé par rundll32 : c'est la DLL, pas l'exécutable, qui identifie le programme.
        if (command.Contains("LogiLDA.dll", StringComparison.OrdinalIgnoreCase))
        {
            return ByFileName["logi_download_assistant.exe"];
        }

        if (ByFileName.TryGetValue(Path.GetFileName(filePath), out var advice))
        {
            return advice;
        }

        return new(
            string.IsNullOrWhiteSpace(fileDescription)
                ? "Programme non reconnu par V0X Cleaner."
                : $"Programme non reconnu par V0X Cleaner. Le fichier se décrit ainsi : « {fileDescription.Trim()} ».",
            "Inconnu. En cas de doute, laissez-le activé ou cherchez son nom avant de le désactiver.",
            Path.GetFileName(filePath) is { Length: > 0 } fileName ? fileName : null);
    }
}
