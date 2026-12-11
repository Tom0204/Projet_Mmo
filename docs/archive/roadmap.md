# Feuille de route

> Les grandes phases du projet et leurs critères de validation.
> Règle : on ne passe à la phase suivante que si la précédente est validée.
> Le détail des tâches est dans `BACKLOG.md`. Les phases lointaines restent volontairement floues :
> on les détaille quand on s'en approche, en discutant de ce que je veux y mettre.

**Phase en cours : P0 — Préproduction**

Le **MVP** (la forêt d'intro, voir `docs/vision.md`) correspond à la fin de **P3**.

---

## P0 — Préproduction
**Objectif :** un projet cadré et un dépôt prêt à accueillir du code.
- [x] Vision et piliers → `docs/vision.md`
- [x] Stack serveur → `docs/adr/0001-stack-serveur.md`
- [x] Backlog initial → `BACKLOG.md`
- [ ] Dépôt Git (LFS, `.gitignore` Unity), structure des dossiers
- [ ] Solution .NET vide qui compile, projet Unity vide, copie des DLL partagées

**Validé quand :** `dotnet build` et `dotnet test` passent dans `server/`, le projet Unity s'ouvre
sans erreur avec `Mmo.Shared.dll` importée, et tout est commité.

## P1 — Fondations réseau
**Objectif :** plusieurs clients connectés à un serveur autoritaire qui se voient bouger.
- Connexion client → serveur (LiteNetLib), vérification de la version du protocole
- Connexion par pseudo, création / sélection d'un personnage (en mémoire)
- Boucle serveur à 20 Hz, déplacements calculés et validés par le serveur
- Interpolation des autres joueurs, prédiction + réconciliation pour son propre personnage

**Validé quand :** 5 clients connectés en local voient chacun les autres bouger de façon fluide,
y compris avec 100 ms de latence simulée.

## P2 — Gameplay de base
**Objectif :** la boucle « tuer, looter, progresser » dans la forêt, à plusieurs.
- Statistiques, santé, ressource (énergie ou rage pour le corps à corps)
- Ciblage, 2 à 3 compétences, cooldowns, portée, dégâts validés par le serveur
- 1 type de mob : patrouille, aggro, poursuite, retour (pathfinding simple)
- Mort, réapparition, butin simple
- Mini-tuto (déplacement, attaque, compétence)

**Validé quand :** plusieurs joueurs tuent des mobs ensemble et ramassent du butin, sans qu'un
client modifié puisse tricher sur les dégâts ou la portée.

## P3 — Persistance (fin du MVP)
**Objectif :** le personnage survit à la déconnexion.
- PostgreSQL en Docker Compose, EF Core
- Comptes avec mot de passe haché
- Sauvegarde / chargement du personnage, inventaire minimal, objets à identifiant unique
- Expérience et niveaux de base

**Validé quand :** je me déconnecte, je reviens, et je retrouve exactement mon état
(position, niveau, inventaire). → **MVP terminé.**

## P4 — Monde et social
**Objectif :** sortir de la forêt. _À détailler à la fin du MVP._
- Fin de la forêt (boss scripté), zone 2 (village), transitions entre zones
- Quêtes, PNJ, premières guildes de missions et réputation
- Chat, groupes ; interest management pour supporter plus de joueurs

**Validé quand :** un petit groupe de testeurs peut jouer plusieurs heures.

## P5 — Contenu
_À détailler plus tard._ Métiers et artisanat, nouvelles classes, donjons, tour infinie,
audio, effets visuels, animations.

## P6 — Ouverture à des testeurs
_À détailler plus tard._ Tests de charge (bots), anti-triche, sauvegardes automatiques,
hébergement sur un VPS, alpha fermée entre amis.
