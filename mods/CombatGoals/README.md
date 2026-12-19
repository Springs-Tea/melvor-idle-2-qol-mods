<h1 align="center"><img src="../../docs/img/art/h-combat-goals.svg" alt="Combat Goals" width="720"></h1>

[Türkçe oyuncu kılavuzu](README.tr.md) · [Guía en español](README.es.md)

<p align="center">
  <a href="../../README.md"><img src="../../docs/img/art/btn-all-mods.svg" alt="All mods" height="46"></a>
  &nbsp;
  <a href="https://github.com/Springs-Tea/melvor-idle-2-qol-mods/releases"><img src="../../docs/img/art/btn-download.svg" alt="Download" height="46"></a>
  &nbsp;
  <a href="https://www.nexusmods.com/melvoridle2/mods/20"><img src="../../docs/img/art/btn-nexus.svg" alt="On Nexus Mods" height="46"></a>
</p>

> How long until Magic 20, while I am also training Hitpoints and Defence?

![The Combat Goals window](../../docs/img/combat-goals.png)

The game's footer tells you how long a skill needs to reach a level you type in, but only for the one skill
you are doing. Combat trains several at once. Combat Goals is that footer line for every combat skill that
is gaining XP: its rate, a goal of your own, and the time left.

While you skill, the footer already shows your XP per hour, the time to a level you type in and when the
materials run out. What it does not say is when the stop you set will end the action: Combat Goals adds that
at the end of the footer. Smithing, Crafting, Fletching, Runecrafting, Beastcrafting, Cooking and Herblore
have stops.

## Contents

- [Opening it](#opening-it)
- [Reading a line](#reading-a-line)
- [Setting a goal](#setting-a-goal)
- [What the rate is measured over](#what-the-rate-is-measured-over)
- [Moving, resizing and folding](#moving-resizing-and-folding)
- [While skilling](#while-skilling)
- [Good to know](#good-to-know)
- [When something is off](#when-something-is-off)

## Opening it

Start a fight. The window appears by itself in the bottom right corner, above the game's bottom bar, and a
round button with the combat icon appears in the strip of round buttons on the right edge of the screen.
That button, or **F10**, closes the window and opens it again; the red X at its top right closes it too.
Outside combat the window and the button are not there.

**To put it aside without closing it**, press the small button beside the X. The window folds down to its
title, which you can drag wherever it is out of the way. The same button, F10 or the round button opens it
again where the title is.

For the first ten seconds of a fight the window says "Waiting for combat XP...": a rate needs a little
history.

## Reading a line

```
[icon] Hitpoints  28      1,271 /hr              1m 56s  left to [ 29 ]
[=============----------------------------------------------------]
```

| Part | What it is |
| --- | --- |
| **Hitpoints 28** | The skill and your level in it. |
| **1,271 /hr** | XP per hour in this skill, in this fight, over the time period chosen at the top. |
| **1m 56s left to [ 29 ]** | The time until the level in the box at that rate. "now" when you are there; "years" when it is that far. |
| The bar | How far you are from your current level's start to the goal. |

Hover over the XP rate or the time left to see how much XP you still need for the next level.
If your goal is higher, a second line shows the XP left to reach it.

Only skills that are **gaining XP right now** are listed, so a melee fight shows three or four lines and
not eight. A skill at its level cap is left out.

## Setting a goal

Type a level into the box at the end of a line, or use its arrows. Until you do, the goal is simply the
next level. A goal you set is remembered for that character; when you reach it, the box moves on to the
next level by itself.

## What the rate is measured over

The box with the clock at the top right of the window, just under the X, picks the period, like the footer's
own: the rate is averaged over the last 1, 5, 10 or 30 minutes of play. A short period follows changes
quickly but jumps around, because XP arrives hit by hit. A long one is steady but slow to notice that you
changed something. Ten minutes is the default.

The rate is always that of **the fight you are in**:

- Leaving combat, or starting to fight another enemy, starts the measurement again. Time spent fishing never
  drags your combat rate down.
- A dungeon counts as one fight from its first enemy to its last.
- After the game was paused or closed, the measurement starts again too: XP gained offline did not arrive at
  a rate anyone could measure.

## Moving, resizing and folding

| | |
| --- | --- |
| Move | Drag the window from any empty spot. |
| Resize | Drag its bottom right corner, from 70% to 200%. Text and icons are redrawn sharp at the new size. |
| Fold | The button beside the X folds the window down to its title, where it stands; the same button opens it again. |
| Close | The X, the round button, or F10. The round button or F10 opens it again. On a folded window they open it up rather than close it. |

The window stays above the game's bottom bar: when new lines would reach the bar, the window moves up, and it
stays there when they go. A window taller than the room above the bar (a large size on a small screen) sits
at the top of the screen instead, and its lower part lies over the bar. Its place, its size, the period, and
whether it is folded or closed are remembered.

## While skilling

Before switching skills, look at the end of the footer. **2.4s · this cycle** is the time left on the
action the footer names, even while you browse another skill. It comes from the game's running timer.
Hunting, Agility and Herblore can show it when the current step has a definite duration. The countdown
disappears while the timer is paused or the duration is unknown. You choose when to switch.

When a stop estimate occupies that space, hover over the estimate to read the cycle time. Both need
the footer to be open with room at the end.

Set a stop on the skill's page and start making something. About ten seconds later the end of the footer,
after the game's own parts, says how long until the stop ends the action, worded the way the footer words its
own times:

![The end of the footer: 2m 4s until Stop Condition, after the game's own parts](../../docs/img/combat-goals-stop.png)

| Part | What it is |
| --- | --- |
| **2m 4s** | How long until your stop ends the action, at the pace of the time period chosen in the footer. It counts down, in bold, written the way the footer writes its time to a level: "less than 1s" in the last second, ">999d" when it is that far. |
| Its tooltip | Your stop, in the words of the stop panel on the skill's page, and the same time. |

A new stop, another recipe, or the game paused or closed starts the measurement again. When the stop is
reached or cleared, the time goes. When the time has run out but the stop is not reached yet (the next item
is late), it is hidden until that item is made, rather than guess. It never pushes the footer's own parts
aside, and it moves along with them as they grow and shrink; when the footer has no room left at its end (a
narrow game window), it is left out. The window is for combat: it does not open while you skill.

## Good to know

- The time left assumes the rate stays what it is. A level up that makes you hit harder shortens it.
- The eight skills it knows are Attack, Strength, Defence, Hitpoints, Ranged, Magic, Prayer and Slayer.
- Everything it remembers is in `mods\CombatGoals\settings.json`. A file that cannot be read is set aside
  as `settings.json.broken` and the defaults are used.

## When something is off

| You see | What it means |
| --- | --- |
| "Waiting for combat XP..." that does not go away | No combat skill has gained XP in the last period: you are not hitting, or every skill being trained is at its cap. |
| No window in combat | It is closed: press F10 or the round button. |
| Only the window's title in combat | It is folded: the button beside the X, F10 or the round button opens it. |
| No window while skilling | The window is for combat. While skilling, look at the end of the footer. |
| No cycle time | The footer needs to show a running action with a definite timer and enough space at the end. If a stop estimate is there, hover over it. |
| No stop estimate | Set a stop in one of the skills listed above and allow about ten seconds of progress. |
| A time without the stop's words in its tooltip | The words come from the stop panel on the skill's page: open that page once. |
| No round button | The log says "The game's widget strip was not found": a game update moved it. F10 still works. |
| Nothing at all | Look for `[CombatGoals] Stopped` in `MelvorModLoader.log`: the mod switched itself off after a game update. |

## Install

<p>Get the zip from <a href="https://github.com/Springs-Tea/melvor-idle-2-qol-mods/releases">Releases</a>, or from <a href="https://www.nexusmods.com/melvoridle2/mods/20">the mod's page on Nexus Mods</a> if you prefer.</p>

1. Install the [Melvor Mod Loader](https://www.nexusmods.com/melvoridle2/mods/2) (0.3.2 or newer).
2. Open the game folder: Steam > right-click Melvor Idle 2 > Manage > Browse local files.
3. Extract the mod's zip there, so the file ends up as `mods\CombatGoals\CombatGoals.dll`.
4. Start the game. `MelvorModLoader.log` in the game folder has a line `Mod loaded: CombatGoals`.

To update, extract the new zip over the old one. To remove the mod, delete `mods\CombatGoals`. Your goals and the window's place are in `settings.json` there.
Your save is never changed.
