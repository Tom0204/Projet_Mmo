# Vision du jeu

> Document de référence, une page. Il dit *pourquoi* on fait le jeu et *ce qu'on ne fera pas*.
> On le relit avant toute décision de design. Il évolue, mais lentement.
> Nom de travail : _à définir_

## Promesse (provisoire)
Un MMORPG en monde ouvert à l'ambiance isekai où l'on se construit une place dans un monde
inconnu, avec comme défi phare une **tour infinie** à gravir seul ou entre amis.

_La promesse pourra changer si une autre feature devient plus distinctive._

## Piliers de design
Les piliers sont les **critères** qui jugent chaque idée. Une nouvelle idée n'est pas un pilier :
elle doit servir au moins un pilier existant, sinon elle part dans « Écarté » ou attend.
Ajouter un pilier est une décision rare et réfléchie.

1. **Liberté de progression** : histoire principale et quêtes secondaires dans l'ordre voulu,
   seulement limitées par le niveau requis.
2. **Réputation et guildes** : on progresse en gagnant la confiance des guildes et des villages,
   ce qui débloque des missions plus dures et mieux récompensées.
3. **Artisanat et métiers** : plusieurs métiers par joueur ; récolter et fabriquer est une vraie
   façon de jouer, pas un à-côté.
4. **Défi coopératif** : donjons, boss et tour infinie sont faisables seul mais valorisent le groupe.

## Fiche d'identité
| Élément | Valeur |
|---|---|
| Genre | MMORPG, monde ouvert + donjons instanciés |
| Ambiance | Fantasy isekai (le joueur arrive d'un autre monde) |
| Vue | 3D, 3e personne |
| Moteur | Unity (C#) |
| Plateforme | PC |
| Modèle économique | Free-to-play total, monnaies uniquement farmables en jeu |
| Équipe / budget | Solo, 0 € |
| Cible de joueurs | MVP : 2 à 10 simultanés. Objectif « rêve » : ~1 000 |
| Inspirations (mécaniques seulement) | Runes of Magic, WoW, Skyrim, Sea of Thieves |

## Périmètre du MVP : la forêt d'intro
Objectif : prouver les fondations réseau sur du vrai contenu du jeu.
- 1 zone : la forêt d'arrivée, avec un mini-tuto (déplacement, attaque, compétence)
- 1 race, 1 classe **corps à corps**, 2 à 3 compétences
- 1 type de mob faible (patrouille, aggro, poursuite, retour)
- 2 à 10 joueurs connectés, déplacement synchronisé, serveur autoritaire
- Mort, réapparition, butin simple, inventaire minimal, sauvegarde du personnage

**MVP validé quand :** plusieurs joueurs se connectent, se voient bouger, tuent des mobs
ensemble, récupèrent du butin, se déconnectent et retrouvent leur personnage intact.

## Non-objectifs (pour l'instant)
- Pas de boss scripté ni de cinématique dans le MVP (prévu juste après)
- Pas de classe à distance ou magique avant que le corps à corps soit solide
- Pas de gacha, d'hôtel des ventes ni d'artisanat avancé avant la phase 5
- Pas de monétisation réelle, jamais (projet perso)
- Pas d'infrastructure lourde (Kubernetes, multi-serveurs) tant qu'un seul serveur suffit
- Aucun contenu repris d'autres jeux (noms, lore, assets) : on s'inspire des mécaniques

## Questions ouvertes liées à la vision
- La promesse : la tour infinie reste-t-elle LA feature distinctive ?
- Une grande map continue ou plusieurs maps reliées ? (⚠️ coûteux à changer, avant P4)
- Une seule classe par personnage ou multiclasse ?
