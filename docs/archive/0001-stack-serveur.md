# ADR 0001 — Stack serveur

- **Statut :** acceptée
- **Date :** 2026-11-27

## Contexte
MMORPG perso en Unity 6000.6.11f1 (3D, 3e personne), solo, 0 €. Objectifs : apprendre le réseau
en profondeur, garder un serveur autoritaire, et permettre à Claude de compiler et tester la
logique serveur sans ouvrir Unity. MVP : 2 à 10 joueurs ; objectif « rêve » : ~1 000.

## Décision
Un **serveur .NET séparé**, qui partage son code de protocole avec le client Unity.

| Brique | Choix | Pourquoi |
|---|---|---|
| Serveur | Application console .NET (LTS actuelle), C# | Même langage que Unity ; build et tests en ligne de commande |
| Boucle | Tick fixe 20 Hz | Assez fluide pour un MMO, faible charge |
| Transport | LiteNetLib (UDP fiable, licence MIT, pur C#) | Fonctionne côté Unity et .NET ; canaux fiable / non fiable |
| Sérialisation | Binaire manuel via `NetDataWriter` / `NetDataReader` (LiteNetLib) | Zéro dépendance de plus, on comprend le format ; MessagePack plus tard si besoin |
| Code partagé | `Mmo.Shared` en `netstandard2.1`, **C# 9 max** | Messages et constantes identiques des deux côtés ; limites de Unity |
| Intégration Unity | `Mmo.Shared.dll` + `LiteNetLib.dll` copiées dans `client/Assets/Plugins/` par un script | Une seule source de vérité pour le protocole |
| Base de données | PostgreSQL (Docker Compose) + EF Core / Npgsql | À partir de P3 seulement ; en P1–P2, tout est en mémoire |
| Authentification | P1 : simple pseudo. P3 : mots de passe hachés (BCrypt) | Pas de complexité avant d'en avoir besoin |
| Tests | xUnit sur `Mmo.Shared` et `Mmo.Server` | Logique serveur testable sans Unity |
| Hébergement | Local ; VPS (Hetzner / OVH) seulement pour des tests à distance | Budget 0 € |

Structure prévue : `client/` (Unity), `server/Mmo.sln` avec `src/Mmo.Server`, `src/Mmo.Shared`,
`tests/`, `infra/docker-compose.yml` (P3), `tools/` (copie des DLL, bots de test).

## Alternatives écartées
- **Serveur Unity headless + Fish-Net / Mirror** : premier résultat plus rapide et physique /
  NavMesh d'Unity disponibles côté serveur. Écarté : serveur lourd, réseau caché par la
  bibliothèque (moins d'apprentissage), et Claude ne peut pas tester le serveur sans Unity.
- **Go, Rust, C++** : performants, mais pas de code partagé avec le client Unity.
- **Redis, Kubernetes, microservices** : inutiles à cette échelle. On en reparlera si un seul
  serveur ne suffit plus.

## Conséquences
- ✅ Contrôle total du protocole et de la simulation ; serveur léger ; tests automatisés faciles.
- ⚠️ **Le serveur n'a ni la physique ni le NavMesh d'Unity.** Parades prévues :
  - P1 : sol plat ; le serveur valide la vitesse et les limites de la zone.
  - P2 : collisions simples (formes de base) et hauteur du terrain exportée depuis Unity (heightmap).
  - P2–P3 : pathfinding des mobs avec une bibliothèque Recast/Detour en C# (piste : DotRecast)
    et un navmesh exporté depuis Unity.
- ⚠️ Plus de travail avant le premier résultat jouable qu'avec une bibliothèque tout-en-un.
- Règle : `Mmo.Shared` ne doit utiliser que des fonctionnalités C# 9 / netstandard2.1.
- Le protocole réseau est versionné : le client et le serveur vérifient leur version à la connexion.

## Points à vérifier au moment de l'installation
- La version LTS actuelle de .NET (sans doute .NET 10, à confirmer sur le site officiel).
- La compatibilité de la dernière version de LiteNetLib avec Unity 6000.6.
- L'état de maintenance de DotRecast (à l'arrivée du pathfinding, en P2).
