# Changelog

## 0.3.0

- Les sessions des navigateurs et la Corbeille Windows ne sont plus cochées d’office (ni vidées par le nettoyage automatique).
- Corbeille de sécurité : les fichiers restent restaurables même après un arrêt brutal de l’application.
- Messages plus justes sur l’espace encore occupé par la quarantaine et sur les points de restauration sans droits administrateur.
- Démarrage et Désinstalleur : plus rien de coupé à la taille de fenêtre par défaut ; « OtherHardware » traduit.
- Fichiers temporaires : le nettoyage supprime aussi les dossiers vides de plus de 24 h.
- Bilan de santé : carte « État du PC » plus lisible ; l’analyse affiche le nombre de fichiers trouvés.
- Analyse et nettoyage : les raccourcis de dossiers (liens, jonctions) ne sont plus suivis.
- Nouvelle section Vie privée : interrupteurs expliqués et réversibles contre la publicité, le pistage et la télémétrie de Windows et d’Edge, avec un bouton « Tout protéger ».
- Menu Aide : icône en forme de livre et infobulle. Bouton « Libérer la RAM » : icône et infobulle qui explique son effet.
- Bilan de santé : seuls les programmes de démarrage facultatifs qui occupent vraiment de la mémoire comptent comme ralentissements ; le nombre de problèmes s'affiche de nouveau dans le titre.
- Nouvelles icônes dans les menus et nouvelle icône de l’application.
- Thème sombre : une image de fond par section.
- Désinstalleur, mises à jour de logiciels et de pilotes, Optimiseur : une pastille « ? » explique chaque élément.
- Menu Outils : infobulles, et « Optimiseur de performances » n'est plus coupé.
- Désinstalleur, Corbeille de sécurité et Restauration système : la liste se charge à l'ouverture de la page.
- Mise à jour de logiciels et de pilotes : la recherche démarre à la première ouverture de la page.
- Démarrage : une infobulle explique chaque programme, tâche et service (à quoi il sert, s'il est obligatoire) ; pour un programme ou un service non reconnu, un clic sur « ? » lance une recherche Web.
- Démarrage : la liste est rechargée à chaque ouverture de la page, pour refléter les changements faits dans Windows.

## 0.2.1

- Registre : chaque sauvegarde .reg a un nom unique (elles ne s'écrasent plus) et les 50 dernières sont conservées.
- Registre : aucune suppression si une clé existante ne peut pas être sauvegardée.
- Registre : une clé ou valeur toujours présente après suppression n'est plus comptée comme réussie.
- Nettoyeur et Doublons : si la mise en quarantaine échoue, le fichier est conservé au lieu d'être supprimé définitivement.
- Analyseur de disque : « Supprimer » est grisé pour les dossiers et fichiers système protégés.
- Démarrage avec Windows : l'option tient compte d'une désactivation faite dans Windows, et la cocher réactive le démarrage.
- Désinstalleur : nom lisible pour les composants Windows identifiés par un code.
- Options : « Quotidien » et « Hebdomadaire » en français ; singulier « 1 enregistrement ».
- Désinstalleur : tri par clic sur les colonnes Programme/Taille (bascule du sens, en plus du menu de tri existant).
- Mise à jour de logiciels : les mises à jour qui exigent un redémarrage (ex. pilotes, gros runtimes) ne s'affichent plus à tort comme échouées.
- Nettoyeur et Registre : l'écran de chargement affiche la catégorie en cours et son nombre d'éléments pendant un gros nettoyage.
- Vérification automatique (silencieuse) d'une nouvelle version au démarrage : un lien discret apparaît dans le menu latéral si une version plus récente existe (ouvre la page de la release ; le téléchargement et l'installation restent une action manuelle depuis Options).

## 0.2.0

- Nouvelles pages : Mise à jour de logiciels (winget), Mise à jour de pilotes (liste + Windows Update), Optimiseur de performances, Aide.
- Section Stockage cloud dans le Nettoyeur (journaux et caches OneDrive, Google Drive, Dropbox).
- Thème appliqué à tous les contrôles.
- Le Bilan de santé remplace la page Accueil : assistant en trois étapes (confidentialité, espace, problèmes).
- Nouveau style unifié (onglets, colonnes, interrupteurs, barre d'actions) : Mise à jour de logiciels, Optimiseur, Démarrage, Nettoyeur, Registre, Désinstalleur.
- Optimiseur : mise en veille des applications (onglets actives / en veille / exclues).
- Démarrage : onglets Menu contextuel et Services Windows.
- Mise à jour de logiciels : progression du téléchargement et de l'installation, plus de blocage de winget, protection contre les redémarrages imposés par les installateurs.
- Registre : seules les 10 dernières sauvegardes .reg sont conservées.
- Vérification des mises à jour sur le dépôt officiel V0X1983/V0X-Cleaner par défaut.
- Mise à jour automatique : « Vérifier maintenant » télécharge la nouvelle version (empreinte SHA-256 vérifiée), l'installe en silencieux puis relance l'application.
- Désinstalleur : déplacement d'un logiciel vers un autre dossier ou disque (jonction laissée à l'ancien emplacement, sauvegarde .reg).
- Menu latéral : message de soutien avec adresse pour un virement.

## 0.1.0

- Nettoyeur système, navigateurs et applications tierces (simulation, exclusions).
- Nettoyeur de registre avec sauvegarde/restauration `.reg`.
- Outils : démarrage, désinstalleur, analyseur de disque, doublons, effaceur, restauration système, bilan de santé.
- Corbeille de sécurité (quarantaine + restauration), élévation UAC à la demande.
- Nettoyage planifié, surveillance en temps réel, vérification des mises à jour.
- Page Accueil, thèmes clair/sombre, packaging (archive portable + script Inno Setup).
