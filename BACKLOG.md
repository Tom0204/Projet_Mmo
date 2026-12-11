# Carnet du projet

> Un carnet, pas un plan. On avance au fil des envies.
> Claude ajoute une ligne dans « Fait » à la fin de chaque tâche.

## En cours
- (rien pour l'instant)

## Fait
- 2026-11-27 : cadrage du projet et choix de la stack (serveur .NET + LiteNetLib)
- 2026-11-27 : CLAUDE.md et ce carnet
- 2026-12-11 : dépôt git (GitHub privé), .gitignore Unity + .NET, Git LFS, solution .NET 10 vide (Mmo.Server, Mmo.Shared, tests xUnit) qui compile et passe les tests
- 2026-12-11 : premier réseau : serveur autoritaire 20 Hz (LiteNetLib 2.1.5), protocole v1 (Welcome, PlayerInput, Snapshot), clients Unity qui affichent une capsule par joueur avec interpolation, tests xUnit dont un test d'intégration à 2 clients

## Idées
_En vrac, une ligne par idée. On pioche dedans quand on veut._
- Boss d'intro « imbattable » + cinématique de K.O. + sauvetage (en multi : instance perso ou phasing ?)
- Zone 2 : village des hommes de la forêt, métiers de récolte, première guilde, donjon dans un arbre
- Guildes de missions avec réputation ; réputation par zone / village
- Plusieurs métiers d'artisanat par joueur
- Amélioration des compétences et des sorts via des quêtes
- Tour infinie (boss tous les 10 étages, gros boss tous les 50, solo ou groupe)
- Races et spécialités ; histoire principale + quêtes secondaires dans l'ordre voulu
- Un peu de gacha, avec des monnaies farmables uniquement
- Réseau : prédiction côté client + réconciliation (supprime le retard de sa propre capsule ; `Sequence` est déjà dans PlayerInput)
- Réseau : bot console qui se connecte et se balade, pour tester à 10-50 joueurs sans lancer 50 Unity
- Réseau : snapshots delta / zone d'intérêt (n'envoyer que les joueurs proches) quand il y aura du monde
- Caméra 3e personne à la souris, déplacements relatifs à la caméra

## Questions à trancher un jour
- Une seule grande map ou plusieurs maps reliées ? ⚠️ coûteux à changer
- Une seule classe par personnage ou multiclasse ?
- Tour infinie : récompenser plus le solo ou le groupe ?
- Le saut est-il utile ?
