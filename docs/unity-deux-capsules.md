# Deux capsules en réseau : mise en place côté Unity

Objectif : un serveur .NET et deux clients Unity connectés ; chaque joueur déplace sa capsule
et voit celle de l'autre bouger.

Ce que fait le code (rappel) :

- Le **client** envoie seulement la direction voulue (touches), 20 fois par seconde.
- Le **serveur** calcule les positions (20 ticks/s, vitesse 5 m/s, monde de 50 × 50 m) et
  renvoie à tous un *snapshot* avec la position de chaque joueur.
- Le client **affiche** ces positions avec ~100 ms de retard pour les lisser (interpolation).
  Il ne décide jamais de sa propre position (serveur autoritaire).

> ⚠️ Conséquence assumée de cette première étape : ta propre capsule réagit avec un petit
> retard (~150 ms en local). C'est normal. La correction s'appelle la *prédiction côté client*,
> c'est l'étape suivante (notée dans le BACKLOG).

---

## 0. Prérequis

- .NET SDK 10, Unity 6000.6.11f1 (déjà dans le README).
- **Git installé et dans le PATH** : le Package Manager d'Unity en a besoin pour installer
  LiteNetLib depuis GitHub. Test : `git --version` dans un terminal.

## 1. Créer le projet Unity dans `client/` (une seule fois)

Unity Hub refuse en général de créer un projet dans un dossier qui existe déjà et n'est pas
vide (`client/` contient déjà `.gitignore` et `Assets/Scripts/`). On passe donc par un dossier
temporaire. Si tu as **déjà** un projet Unity dans `client/`, saute à l'étape 2.

1. Unity Hub → **Projects** → **New project**.
2. Éditeur : **6000.6.11f1**. Modèle : **Universal 3D** (URP).
3. **Project name** : `client_tmp`. **Location** : le dossier racine du dépôt (celui qui contient `client/` et `server/`).
4. **Create project**, attends l'ouverture de l'éditeur, puis **ferme Unity**.
5. Dans l'explorateur de fichiers, copie les dossiers `Assets`, `Packages` et `ProjectSettings`
   de `client_tmp/` vers `client/` (accepte la fusion du dossier `Assets`).
6. Supprime le dossier `client_tmp/`.
7. Unity Hub → **Projects** → **Add** (flèche) → **Add project from disk** → choisis `client/`.
8. Ouvre le projet. ✅ Tu dois voir `Assets/Scripts/Network/` dans la fenêtre **Project**
   (avec des erreurs rouges dans la Console pour l'instant : normal, LiteNetLib manque).

## 2. Installer LiteNetLib (paquet Unity)

L'auteur de LiteNetLib demande d'utiliser les **sources** dans Unity (pas la DLL précompilée),
car elles contiennent des correctifs propres à Unity.

1. Menu **Window → Package Management → Package Manager**
   (sur certaines versions de Unity 6 : **Window → Package Manager**).
2. Bouton **+** en haut à gauche → **Install package from git URL…**
3. Colle : `https://github.com/RevenantX/LiteNetLib.git?path=LiteNetLib#2.1.5` → **Install**.
4. ✅ « LiteNetLib » apparaît dans la liste *In Project*. Le numéro de version affiché peut
   être bizarre (1.0.1-1) : le `package.json` de l'auteur n'est pas à jour, mais c'est bien le
   code de la version 2.1.5 (le `#2.1.5` de l'URL).

> La version `2.1.5` doit rester la même que dans `server/src/Mmo.Shared/Mmo.Shared.csproj`.
> Si tu montes l'une, monte l'autre.

## 3. Copier `Mmo.Shared.dll` dans Unity

Dans un terminal, à la racine du dépôt :

```bash
cd server
dotnet build
```

✅ La sortie contient `Mmo.Shared.dll copié dans …client/Assets/Plugins/`. Reviens dans Unity :
la Console ne doit plus avoir d'erreurs rouges.

À refaire **après chaque modification de `Mmo.Shared`** (la DLL n'est pas versionnée).

> Si la Console affiche *« Unable to resolve reference 'LiteNetLib' »* : clique sur
> `Assets/Plugins/Mmo.Shared.dll`, décoche **Validate References** dans l'Inspector, **Apply**.

## 4. Préparer la scène

Ouvre `Assets/Scenes/SampleScene` (double-clic).

1. **GameObject → 3D Object → Plane**. Dans l'Inspector, **Transform → Scale** : `5, 1, 5`
   (un Plane fait 10 m, donc 50 × 50 m = la taille du monde côté serveur).
2. **GameObject → Create Empty**, renomme-le `Network` (F2).
   **Add Component** → tape `Network Client` → sélectionne-le.
   Laisse **Server Address** = `127.0.0.1` et **Server Port** = `9050`.
3. Sélectionne **Main Camera** → **Add Component** → `Follow Camera`.
4. **Ctrl+S** pour sauvegarder la scène.

## 5. Premier test : un client

1. Terminal : `cd server` puis `dotnet run --project src/Mmo.Server`.
   ✅ `Mmo.Server démarré (protocole v1) sur le port UDP 9050, 20 ticks/s.`
   (Windows peut demander d'autoriser le pare-feu : réseaux privés suffit.)
2. Dans Unity : **Play**.
3. ✅ Console Unity : `[réseau] je suis le joueur 0 …`. ✅ Terminal serveur : `joueur 0 connecté (1 en ligne)`.
4. ✅ Une capsule **bleue** sur le plan ; elle avance avec **ZQSD** (ou WASD selon ton clavier,
   ou les flèches) et la caméra la suit.

## 6. Le vrai test : deux clients

Il faut deux instances du jeu. La plus simple : un build Windows + l'éditeur.

1. **Edit → Project Settings → Player → Resolution and Presentation** :
   **Fullscreen Mode** = `Windowed`, largeur `1280`, hauteur `720`
   (sinon le build prend tout l'écran).
2. **File → Build Profiles** → profil **Windows** → vérifie que `SampleScene` est dans la
   liste des scènes → **Build** → choisis le dossier `client/Builds/` (ignoré par git).
3. Serveur lancé (étape 5.1), lance `client/Builds/<nom>.exe`, puis **Play** dans l'éditeur.
4. ✅ Chaque fenêtre montre **deux capsules** : la tienne en bleu, l'autre en orange.
5. ✅ Bouge dans une fenêtre : la capsule correspondante bouge dans l'autre, avec un léger retard.
6. ✅ Ferme le build : la capsule orange disparaît dans l'éditeur, et le terminal affiche
   `joueur N déconnecté`.

Alternative sans build : le paquet officiel **Multiplayer Play Mode** de Unity (instances
virtuelles dans l'éditeur). Son menu change selon les versions : suis la doc officielle
(https://docs.unity3d.com/Packages/com.unity.multiplayer.playmode@latest).

## Ça ne marche pas ?

| Symptôme | Piste |
|---|---|
| `déconnecté : ConnectionFailed` | Le serveur n'est pas lancé, ou mauvais port / adresse. |
| `connexion refusée : clé ou version invalide` côté serveur | Client et serveur pas à la même version : refais `dotnet build` et relance les deux. |
| Erreurs `LiteNetLib` introuvable | Étape 2 pas faite (ou Git absent du PATH : redémarre Unity Hub après l'avoir installé). |
| Erreurs `Mmo.Shared` introuvable | Étape 3 pas faite. |
| La capsule ne bouge pas | Clique dans la fenêtre Game pour lui donner le focus clavier. |
| Le build se déconnecte quand il n'a pas le focus | Ne devrait pas arriver (`Application.runInBackground = true`) : signale-le. |

## Réglages

- Serveur : `server/src/Mmo.Server/config/server.json` (port, ticks/s, vitesse, taille du monde,
  joueurs max). Pas besoin de recompiler, juste relancer.
- Client : composant **Network Client** (adresse, port, retard d'interpolation, couleurs).
