# Projet MMORPG

Projet perso d'apprentissage : client Unity 6000.6 (3D, 3e personne) + serveur .NET autoritaire.
Contexte et conventions : [CLAUDE.md](CLAUDE.md). Carnet de bord : [BACKLOG.md](BACKLOG.md).

## Structure

| Dossier | Contenu |
|---|---|
| `client/` | Projet Unity (à créer via Unity Hub dans ce dossier) |
| `server/` | Solution .NET `Mmo.slnx` : `Mmo.Server` (console), `Mmo.Shared` (netstandard2.1, C# 9), tests xUnit |
| `tools/` | Scripts (copie des DLL vers Unity, bots de test…) |
| `infra/` | Docker Compose (PostgreSQL, plus tard) |
| `docs/` | Documents de cadrage archivés |

## Prérequis

- [.NET SDK 10](https://dotnet.microsoft.com/download) (la version est figée par `server/global.json`)
- [Git LFS](https://git-lfs.com) : lancer `git lfs install` une fois sur la machine, **avant** de cloner
- Unity 6000.6.11f1

## Serveur

```bash
cd server
dotnet build
dotnet test
dotnet run --project src/Mmo.Server
```

## Prototype réseau : deux capsules

Un serveur et deux clients Unity qui se voient bouger : voir
[docs/unity-deux-capsules.md](docs/unity-deux-capsules.md) (mise en place pas à pas).

`dotnet build` copie automatiquement `Mmo.Shared.dll` dans `client/Assets/Plugins/` dès que le
projet Unity existe. À relancer après toute modification de `Mmo.Shared`.

## Git LFS

Les binaires (textures, modèles, sons, vidéos, polices, DLL…) passent par Git LFS,
voir `.gitattributes`. Vérifier qu'un fichier est bien suivi : `git lfs ls-files`.

## Fusion des scènes et prefabs Unity (UnityYAMLMerge)

`.gitattributes` déclare `merge=unityyamlmerge` pour les fichiers YAML d'Unity.
Pour l'activer, ajouter une fois dans sa config git locale (adapter le chemin à son installation Unity) :

```bash
git config merge.unityyamlmerge.name "Unity SmartMerge"
git config merge.unityyamlmerge.driver "'C:/Program Files/Unity/Hub/Editor/6000.6.11f1/Editor/Data/Tools/UnityYAMLMerge.exe' merge -p %O %B %A %A"
```

Sans cette config, git fait une fusion texte classique : rien ne casse.

Dans Unity : *Edit > Project Settings > Editor* : **Version Control Mode = Visible Meta Files**
et **Asset Serialization Mode = Force Text** (valeurs par défaut sur Unity 6, à vérifier).
