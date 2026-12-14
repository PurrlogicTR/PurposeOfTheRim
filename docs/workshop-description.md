# Steam Workshop description

Superseded by `Workshop/description.bbcode` (hybrid format). Kept for the French text.

Ready-to-paste descriptions for the Steam Workshop page (Steam BBCode), in English and in French.
Each one stays under the 8,000-character limit of a Workshop description.

- Every figure comes from the mod's Defs and code, counted on 2026-12-13: 33 drives
  (`Defs/DriveDefs.xml`), 76 goals with 39 life dreams, 12 milestones and 25 personal goals
  (`Defs/ObjectiveDefs.xml`), 10 nightmares (`Defs/NightmareDefs.xml`), 38 signature traits and
  5 scars (`Defs/TraitDefs_*.xml`), hourly checks and assignment of colonists who have no purpose
  yet (`Source/Core/PurposeEngine.cs`). Update the text when the content changes.
- Names follow the in-game labels: English Defs and Keyed (the tab is called Purpose in English),
  and `Languages/French` for the French text (the tab is called Aspiration, a drive is a "moteur").
- The first upload from inside RimWorld uses the `About/About.xml` description. Paste this text
  on the Workshop page afterwards, and check it again after each upload from the game.

## English

```bbcode
[b]Every colonist wants something. And fears something.[/b]
Purpose of the Rim gives each colonist a drive, dreams to chase and a private nightmare, without adding another need to manage.

[h2]What it adds[/h2]
[list]
[*][b]A drive that fits who they are.[/b] 33 drives weighted by personality: healer's soul, predator, loner, zealot, builder, void-hunter and more.
[*][b]Four goals at a time.[/b] One life dream, one milestone and two personal goals, drawn from 76. Milestones and personal goals renew a day after they are reached, and finished goals stay in the colonist's history.
[*][b]Life dreams that make legends.[/b] They start hidden, reveal themselves in a letter and grant one of 38 unique traits when fulfilled.
[*][b]One private nightmare.[/b] Burning alive, outliving their child, freezing alone in the dark: 10 fears that react to what happens in play and can leave one of 5 lasting scars.
[*][b]The Purpose tab.[/b] It shows what each revealed goal asks for and how close the colonist is.
[/list]
Ignoring a goal costs nothing. Reaching one lifts their mood.

[h2]Compatibility[/h2]
RimWorld 1.6 and 1.7. Requires Harmony.
Can be added to an existing save: colonists receive their goals within the first in-game hour. Removing it from an ongoing save is not supported.
Royalty, Ideology, Biotech, Anomaly and Odyssey goals only appear when the DLC is active.
With Trauma of the Rim, drives follow each colonist's hidden personality. Without it, they follow their traits.
Optional goals for Vehicle Framework, Vanilla Psycasts Expanded, Vanilla Skills Expanded, Vanilla Fishing Expanded and Vanilla Factions Expanded - Pirates.
Light on performance: goals are checked once per in-game hour.

[h2]Languages[/h2]
English, French, German, Spanish and Russian are fully translated (machine translation). Simplified Chinese and Japanese are partly translated: the rest shows in English. Corrections are welcome on GitHub.

[h2]For modders[/h2]
Drives, goals and nightmares can be added in plain XML. The guide is in docs/MODDING.md on GitHub.

[h2]Bugs and source code[/h2]
Report bugs on GitHub, with your log file if you can.
Made by Fandeline. Source code on GitHub, MIT license: [url=https://github.com/PurrlogicTR/PurposeOfTheRim]github.com/PurrlogicTR/PurposeOfTheRim[/url]
```

## Français

```bbcode
[b]Chaque colon veut quelque chose. Et craint quelque chose.[/b]
Purpose of the Rim donne à chaque colon un moteur, des rêves à poursuivre et un cauchemar intime, sans ajouter de besoin à gérer.

[h2]Ce que le mod ajoute[/h2]
[list]
[*][b]Un moteur à son image.[/b] 33 moteurs pondérés par la personnalité : âme de soigneur, prédateur, solitaire, zélote, bâtisseur, chasseur du vide, entre autres.
[*][b]Quatre objectifs à la fois.[/b] Un rêve d'une vie, une étape majeure et deux objectifs personnels, tirés parmi 76. Étapes et objectifs personnels se renouvellent un jour après leur réussite, et ceux qui sont accomplis restent dans l'histoire du colon.
[*][b]Des rêves qui font des légendes.[/b] Cachés au départ, ils se révèlent par une lettre et donnent, une fois accomplis, l'un des 38 traits uniques.
[*][b]Un cauchemar intime.[/b] Brûler vif, survivre à son enfant, geler seul dans l'obscurité : 10 peurs qui réagissent à ce qui arrive en jeu et peuvent laisser l'une des 5 cicatrices durables.
[*][b]L'onglet Aspiration.[/b] Il montre ce que demande chaque objectif révélé et où en est le colon.
[/list]
Ignorer un objectif ne coûte rien. En atteindre un remonte le moral.

[h2]Compatibilité[/h2]
RimWorld 1.6 et 1.7. Harmony est requis.
S'ajoute à une partie en cours : les colons reçoivent leurs objectifs dans la première heure de jeu. Retirer le mod d'une partie en cours n'est pas pris en charge.
Les objectifs de Royalty, Ideology, Biotech, Anomaly et Odyssey n'apparaissent que si le DLC est actif.
Avec Trauma of the Rim, les moteurs suivent la personnalité cachée de chaque colon. Sans lui, ils suivent ses traits.
Objectifs optionnels pour Vehicle Framework, Vanilla Psycasts Expanded, Vanilla Skills Expanded, Vanilla Fishing Expanded et Vanilla Factions Expanded - Pirates.
Léger pour les performances : les objectifs sont vérifiés une fois par heure de jeu.

[h2]Langues[/h2]
Anglais, français, allemand, espagnol et russe sont traduits en entier (traduction automatique). Le chinois simplifié et le japonais sont traduits en partie : le reste s'affiche en anglais. Les corrections sont bienvenues sur GitHub.

[h2]Pour les moddeurs[/h2]
Moteurs, objectifs et cauchemars s'ajoutent en XML pur. Le guide se trouve dans docs/MODDING.md sur GitHub.

[h2]Bugs et code source[/h2]
Signalez les bugs sur GitHub, avec votre fichier de log si possible.
Créé par Fandeline. Code source sur GitHub, licence MIT : [url=https://github.com/PurrlogicTR/PurposeOfTheRim]github.com/PurrlogicTR/PurposeOfTheRim[/url]
```
