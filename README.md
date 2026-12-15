# Accessibility

Helps tell archers apart without relying on colour alone:

- a **thick outline** in the player's colour around each archer, outside the game's own
  black outline;
- a **permanent label**, P1 to P8, above each archer, above the arrow counter;
- a **colorblind-safe palette** (Okabe-Ito) for both, instead of the archers' own colours.

A mod for **FortRise 5** (>= 5.3.3). It is a display option: it works in every mode as
soon as the mod is enabled.

## Installation

1. Install FortRise 5 and start the game through `FortRise.exe`.
2. Copy `release/Ebe1.Accessibility` into `<TowerFall>/FortRise/Mods/`.

Settings are under **Options > Mods > Accessibility**.

## Why

The archers are told apart mostly by greens, reds and pinks - exactly the pairs that
deuteranopia and protanopia merge. The game only shows who is who (P1, P2...) at the
start of a round.

| | |
|---|---|
| Colorblind-safe palette | P1 orange, P2 sky blue, P3 bluish green, P4 yellow, P5 blue, P6 vermillion, P7 reddish purple, P8 white. In a team match, the two teams are blue and orange. |
| Archer colors | the archer's own colour, or its team colour |

The label carries a number, so nothing ever depends on the colour alone.

## Details

- The outline is drawn where the game draws its black outline, once per archer, on every
  visible part (body, head, bow, wings, shield...). A tint cannot turn a sprite into a
  solid colour - it multiplies - so a small shader (`shader/silhouette.fx`) keeps the
  sprite's shape and fills it. Run `shader/build.bat` after changing it.
- The label keeps the same size on screen when the camera pulls back (the **Zoom** mod).
- An invisible archer stays invisible: no label while it is hidden.

## Settings

| Setting | Effect |
|---------|--------|
| Outline (pixels) | 0 (off) to 3, default 2 |
| Player labels P1-P8 | the permanent label |
| Label size | 1 to 3 |
| Colors | `Colorblind-safe` or `Archer colors` |
