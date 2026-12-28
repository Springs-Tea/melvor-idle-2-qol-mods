# Changelog

From 0.3.0 on all the mods share one version, the repository's. Before that each mod had its own.

## Unreleased

- **Combat Simulator** lists every supply and drop in Details, with totals for the simulated fight.
- **Combat Goals** shows the current skill cycle's time left in the footer, even on another skill's page.
- **Combat Goals** shows the XP left to your next level and your goal when you hover over the rate or time.
- **Kills in Combat** shows this session's kills of the current enemy when you hover over the count.
- **Dungeon Completions** shows how many runs you finished this session when you hover over a count.
- **Away Summary** shows starting and ending balances and the net change when you hover over bank items or gold.
- **Item Encyclopedia** tracks limited shop purchases, including upgrades, and quests completed for the
  selected item. **Still to collect** deducts bank stock once from remaining purchases and visible hand-ins.
- **Item Encyclopedia** separates bank and equipped counts on hover and shows how many more of a
  fixed ingredient you need in the bank.
- **Item Sources** lists the first three materials you still need to collect at the top of a Make plan.
- **Item Sources** keeps the tooltip of a reward in front of the box that lists it.
- **Item Sources, Item Encyclopedia and Combat Simulator** now include the common or rare loot roll
  in Thieving chances. Strawberry Cake from the Chef has a base chance of 1.5% per successful theft.
- **Skill Bonuses** reads the skill panels in 0.11.9 again, including bonuses for recipes with several
  products. The five skill rates windows can read the game's bonus names again.
- **Recipe Rates** restores the hourly breakdown under the game's XP tooltip in 0.11.9, including the
  selected potion in Herblore.
- **Recipe Rates** names the cost that runs out first or shows how much more you need to start.
- **Skill Bonuses** shows every stat a source affects for the selected recipe when you hover over it.
- **Astrology Overview** shows the knowledge and studies left until the next minor node.
- **Fishing Rates, Mining Rates, Woodcutting Rates, Firemaking Rates, Hunting Rates and Thieving Overview**
  let you search by name, place or category. Gold highlights compare the matches. Clear the search to
  return to your place in the list.
- **Recipe Rates** no longer shows too much XP per hour for items with several steps when you have a chance
  to skip a step. It also counts normal preservation on failed cooks, and doubling on Firemaking currency.




## 0.6.0

- For **Melvor Idle 2 0.11.9-alpha.6**, install **Melvor Mod Loader 0.3.2** before updating the mods.
  Older loaders can crash at startup.

- **Recipe Rates** shows the level your materials should take you to, or the XP still needed for the
  next level, in each recipe's XP tooltip.
- **Recipe Rates** shows what logs and lanterns give per hour and the chance of each product per burn.

- **Combat Simulator** copies the open character in memory. A missing or old save file date can no longer
  stop a scan or select the wrong character.

- Thanks to m4rmzNexus, ten mods now include Turkish and Spanish text and player guides.
  Set the Steam launch options to `-- --qol-language=tr` or `-- --qol-language=es`.

- **Item Encyclopedia** keeps your place in Details when item counts change and shows reward tooltips
  above the window for chests, geodes and nests.
- **Combat Simulator**: the simulator follows the loadout, equipment and stance you wear. When your choices on the
  left differ from what you now wear, Setup shows both and asks: **Use worn equipment** or **Keep my choices**.
  Results stay with the equipment they were simulated with, and nothing is cleared without a word.
- **Combat Simulator** shows the first supply shortage in From bank scans, including spare ammunition
  in the bank or the runes still needed for another cast. Your live fight stays unchanged.
- **Firemaking Rates**, a new mod: on the Firemaking page, a round button opens one line per log and lantern, with
  its picture, its category, the time of a fire, and what an hour burns, gives in Firemaking XP (the same number the
  page writes on each log), costs and brings in gold from the ash, charcoal and other items a fire gives. The best of
  each column is gold, a click on a column's name sorts by it, the log the page shows is lit, a locked log is greyed
  with the level it needs, and a click on a line opens that log on the page while nothing burns; while a log burns it
  only scrolls to it, so the fire is never touched.
- **Hunting Rates**, a new mod: on the Hunting page, a round button opens one line per animal, with its
  picture, its location, the time of a catch, and catches, Hunting XP, gold and traps per hour for your
  character. How surveying, tracking, trapping and escapes join into a catch was measured in the game; the
  surveys of a hunt and the XP range of a catch are the ones the Hunting page writes. XP and Gold of an animal
  above level 7 wait for 5 of its catches at its level. The best of each column is gold, a click on a column's
  name sorts by it, the animal the page shows is lit, a locked animal is greyed with the level it needs, and a
  click on a line opens that animal's location and selects it on the page without starting to hunt; while you
  hunt, it only shows. A line's tooltip has the whole hour.
- **Woodcutting Rates**, a new mod: on the Woodcutting page, a round button opens one line per tree, with its
  picture, its category, the time of one log, and logs, Woodcutting XP and gold per hour for your character: the hits
  a cut takes (a hit takes 1, a double hit 2) and the XP coming with a cut were measured in the game. The best of each
  column is gold, a click on a column's name sorts by it, the tree you are cutting is lit, a locked tree is greyed with
  the level it needs, and a click on a line scrolls the Woodcutting page to that tree's whole card, beside the window,
  without starting to cut. The window first opens at the right of the page, beside the cards.
- **Mining Rates**, a new mod: on the Mining page, a round button opens one line per rock, with its picture, its
  category, the time of one ore, and ore, Mining XP and gold per hour, from the game's own numbers for your
  character and the game's own rule for breaking a rock. Mining XP comes once a break, as measured in the game on
  Runite Ore and Topaz Vein. The best of each column is gold, a click on a column's name sorts by it, the rock you
  are mining is lit, a locked rock is greyed with the level it needs, and a click on a line scrolls the Mining page
  to that rock's whole card, beside the window, without starting to mine. The window first opens beside the cards.
  A line's tooltip has the whole hour.
- **Combat Simulator**: Lowest hitpoints, First death, Safe, Max hit and Best drop have no range, so against
  another setup or an item they are now grey where they differ ("could be luck, no range"), unless only one of
  the two died or the game's own numbers decide it, and the line says which. A shortened best drop is whole in
  its line's tooltip, and Fought is no longer coloured.
- **Combat Simulator**: Find upgrades judges each item against your setup as Compare judges B against A, with the
  luck the two met alike taken off, so a small real gain from an item that fights like your setup can turn
  green; where the same dice decide a change, Details gives it with its ± ("+14%" over "± 9.1%"). Details' small
  lines part at their "·" and never part a ± from its number.
- **Combat Simulator**: nothing in the window is cut at any size any more. Long lines (the line above the list,
  a "Found in" place, names in Details, History, Where and the earlier scans) go on to a second line; a name too
  long for a line of the list ends in "..." with the whole name in its tooltip, and a long enemy name leaves
  Fight without its picture, or with just "Fight", the whole words in its tooltip.
- **Item Sources**: an item upgrade is named after the item it makes instead of by its id
  ("StuddedElkLeatherBootsU").
- **Combat Simulator**: Compare fights A and B with the same dice and takes the luck they met alike off the bar
  for green and red, so a smaller difference can be coloured when two setups fight alike; Details writes the
  lead with how far luck could move it ("A by 48% ± 47%").
- **Combat Simulator**: at its largest size the window no longer comes down over the game's bottom bar after
  you swap an item (Undo changes); that size is now 110% instead of 115%. A weapon's Spell box no longer makes
  the window wider, and a spell with a long name shows whole in it.
- **Combat Simulator**: in Fights, a **Stance** box under the slots chooses the attack stance to fight in,
  from the game's own stances of the weapon on the left (a swapped weapon of another kind brings its own).
  Its first choice is the one the game has selected, "As now: Accurate" when it can tell. Every result names
  the stance it was fought in ("as the game has it" when you did not choose one): under the setup in Details,
  in a line's tooltip, in Compare, for an item of Find upgrades that fought in another stance, and in
  History. Fight switches to a stance you chose.
- **Combat Goals**: while you make something with a stop set (Smithing, Crafting, Fletching, Runecrafting,
  Beastcrafting, Cooking or Herblore), the end of the game's footer says how long until the stop ends the action,
  in the footer's own words: "1m 38s until Stop Condition". Its tooltip names the stop as the skill's page does.
  The window's small tooltips now sit on the game's dark tooltip panel, and the window first opens above the
  game's bottom bar and stays above it.
- **Item Encyclopedia**: **View Item Stats** in the details of every weapon, armour piece, ring, amulet and ammo
  opens the game's own item stats window for it, also for gear you do not have yet: every bonus compared with
  what you wear, TAB for the other loadouts, as from the bank.
- **Combat Simulator**: a **Columns** button over the list chooses which of 43 numbers it shows and in which order
  (runes, ammo and prayer points used, what supplies cost, net gold, Safe or Risky, the enemy's biggest hit, XP per
  skill, dungeon runs and more), with presets; more than fit scroll sideways inside the window. The first click on
  a column now puts the best fights on top, so Food sorts the least first, and a small arrow after the column's
  name shows the direction.
- **Combat Goals**: the window has the game's large pop-up frame, like the Item Encyclopedia and the Combat
  Simulator: its name on the paper title, a button beside the red X that folds it down to its title (remembered),
  and the X to close it where the eye was. The time period box, with the footer's clock, sits just under the title
  bar.
- **Combat Simulator**: a "Wear this setup first" box above Fight, off until you tick it. Ticked, Fight first
  changes to the loadout you simulated and puts on the items you swapped in, from your bank, through the
  game's own actions; an item that is not in your bank, or whose old piece your bank has no room for, is skipped
  and its slot stays as it is. The text above the button names every step, and Fight never does more than it
  says.
- **Combat Simulator**: every rate has a 95% range, on a line's tooltip and under each number in Details.
  "Compared with" says better or worse only when the two ranges do not overlap, and "could be luck" when they
  do; a skill one setup never trains is a real 0. **Go on until** beside "Each fight lasts" keeps a fight going
  until its numbers are known to ± 1% to ± 10%, 12 hours at most.
- **Combat Simulator**: a two-handed weapon fills both hands on the left, as on the game's equipment screen, and a
  result says when the copy wore something other than the slots show. Picking the loadout's own item no longer
  counts as a change.
- **Fishing Rates**, a new mod: on the Fishing page, a round button opens one line per fishing spot, with the
  pictures of its fish, the time of a catch, and catches, Fishing XP, gold and bait per hour, from the game's own
  numbers for your character. The best of each column is gold, a click on a column's name sorts by it, the spot the
  page shows is lit, a locked spot is greyed with the level it needs, and a click on a line opens that spot on the
  Fishing page without starting to fish. A line's tooltip has the whole hour.
- **Combat Simulator**: **Compare** runs two setups, A and B, with one press of Simulate, from the same moment of
  your character, and shows every fight with which setup is better and by how much, both numbers side by side,
  how many fights each one wins, and in Best for where each setup does best. Better or worse only when the 95%
  ranges say so; otherwise "could be luck".
- **Thieving Overview**, a new mod: on the Thieving page, a round button opens one line per Thieving target of
  every place you have found, with success, time per try, and XP, gold, rare items and food per hour, and Safe or
  Risky, from the game's own numbers for your character. The best of each column is gold, a click on a column's
  name sorts by it, Best for lists the targets that give an item, a locked target shows as ??? with what it needs,
  and a click on a line opens that target's place without starting to steal. In View Possible Rewards each
  reward's quantity tells its number per hour, and the card of a target that can knock you out gets a Risky tag.
- **Combat Simulator**: **Find upgrades**, under a fight's details, tries the items you choose (by slot, where they
  come from or name, up to 40 at a time) against that fight with the same luck as your setup, and lists them by
  what they add, with where each comes from and "In your bank" for what you have already.

## 0.5.0

For Melvor Idle 2 0.11.6-alpha.1 with Melvor Mod Loader 0.1.3 or newer (tried with 0.2.0). Three new mods.

- **Astrology Overview**, a new mod: on the Astrology page, a round button opens one list of your
  constellations. Node choices ready to make come first, then the shortest study time to the next unlock,
  with what that unlock needs and, for a locked constellation, what it still misses. Click a row to open it.
- **Skill Bonuses**, a new mod: on a skill's page, a round button opens every bonus of the selected recipe,
  tree or plot, with where each comes from: mastery ranks, constellations, potions, shop upgrades, equipment.
  The game shows only the totals; the sources add up to them.
- **Away Summary**, a new mod: come back to the game after a while in another window, and a summary in the
  look of the game's own "Welcome Back" window says what changed while you were away: the XP and levels,
  the items gained and used, gold, and when an action stopped or what a defeat cost.
- **Combat Simulator**: a button beside the X folds the window down to its title, as in the Item Encyclopedia,
  and the window remembers it. Folded, the title follows a scan ("Simulator · 4 of 12", then "Simulator · Done:
  12 fights"); opened again, the window has the same tab, list, sort and selected fight. After Cancel the window
  says how far the scan got ("Stopped: 4 of 12"), and in Best for the fight you clicked stays selected when a
  better stance of it comes in.
- **Combat Simulator**: each enemy's card in the game's combat areas menu gets a small tag with your newest
  scan of that enemy: Safe or Risky, then XP and deaths per hour. It is grey and says "Other setup" when that
  scan was made with other equipment, stance, spell, food or prayers; a click opens the scan in the simulator.
  Opening the menu never simulates anything; a box at the bottom of History hides the tags.
- **Item Sources**: a tooltip kept open with Alt has a Make button for anything a skill makes from materials.
  Enter how many you want and it lists every step down to what you gather or find, under its skill: how many
  are needed, what your bank already covers, what is still to make or get, and how long each step takes at
  your current rate.
- **Item Sources**: the game's drop lists, in View Enemy Stats (Drops) and on a thieving target's View
  Possible Rewards, get the tooltip of "Found in" on each chance: how many kills or tries it usually takes.
  A thieving target also gets a tag with your successful tries beside its name.

## 0.4.1

For Melvor Idle 2 0.11.6-alpha.1 with Melvor Mod Loader 0.1.3 or newer (tried with 0.2.0).

- **Combat Simulator**: a long scan with many deaths no longer crashes the game. A simulated fight reached
  into the running game's music each time it started or the copy died; a From bank scan of several hours
  could close the game that way once the food was gone. Simulated fights now leave the music alone (they
  could also change the track you were hearing), and a From bank fight ends once you have died ten times in
  a row without food or a kill, with a note that says so.
- **Combat Simulator**: a Food/kill column, for when food is short: the fight with the smallest number makes
  your food last longest, and the first click on the column puts it on top. Details add food and healing per
  kill and how many kills the food in your bank is enough for, and "Compared with" says how food per kill
  changed. A From bank fight now says when the food ran out, and how many kills it had made by then.
- **Combat Simulator**: the first click on Deaths puts the fights you survive on top. A long note under
  "Other stances" keeps its beginning: it is written on two lines. The window stays above the game's bar
  along the bottom of the screen and is never larger than the room above it.
- **Combat Simulator**: fights with the same number in the sorted column stand with the better XP first, and
  a fight that could not be simulated stays at the bottom whichever way the list is sorted.
- **Item Sources** and **Item Encyclopedia**: rest the pointer on a chance under "Found in" and a small
  tooltip says what it means in kills or tries: "Half the time within 1,386 kills. 9 times in 10 within
  4,605." In Item Sources the list now stays open while you move from "Found in" onto it, in the bank and on
  a tooltip kept open with Alt.
- The small tooltips in the mods' windows (the words that appear when the pointer rests on a button or a
  name) now sit on the game's dark tooltip panel. They were bare words on top of whatever was under them.

## 0.4.0

For Melvor Idle 2 0.11.6-alpha.1 with Melvor Mod Loader 0.1.3 or newer (tried with 0.2.0). A seventh mod.

- **Item Encyclopedia**, a new mod: every item of the game in one window (F9, or the round button with the
  book on the right edge of the screen). Search, sort, filter by kind, slot, combat style, weapon, skill and
  where an item comes from, down to one area or dungeon, and read everything about an item: the game's own
  item panel, how many you have, every enemy, recipe, chest and purchase that gives it, and everything it is
  used in. Click an ingredient to open it; Back returns. A button beside the X folds the window down to its
  title, to put it aside without closing it, and the filters keep your last five searches one click away.

## 0.3.0

For Melvor Idle 2 0.11.6-alpha.1 with Melvor Mod Loader 0.1.3. The result of reading every line of the six
mods before the repository was made public: no new features, many things made right.

### Combat Simulator

- A scan that was cut off by opening another character could show its results under the new character.
- Opening the window again shows the equipment, loadouts, spells and food of that moment, not those of the
  first time it was opened.
- A cancelled fight is no longer listed, ranked and kept in the history as if it had been run.
- The snapshot is only taken from a save the game wrote at that moment; an older file is refused.
- "Unlimited" supplies cover food that is selected but nearly used up; "From bank" no longer hands a swapped
  pile of arrows more than you own.
- The Fight button checks that the area is unlocked for this character, and its note says exactly what it
  will do.
- A run stops by itself, with a message, should a game version keep the simulated copies in memory.
- An error that repeats is written to the log once, not six times a second.

### Item Sources

- A tooltip kept open with Alt no longer stays on the screen after going back to the main menu.
- Alt+Tab, Alt+Enter and AltGr no longer count as the Alt key: it is Alt by itself, when it is let go.
- A long list is cut off cleanly, saying how much was left out.
- When the game's data cannot be read, the tooltip says so instead of "Reading..." for ever.

### Combat Goals

- After a game update that breaks it, it stops with one line in the log instead of writing an error twice a
  second for as long as the game runs.
- Settings are saved once a second at most, and written whole: a crash can no longer leave a broken file,
  and a file that cannot be read is set aside instead of being overwritten.
- A level cap that rises while the window is up is followed.

### All mods

- Work that happens "a few times a second" is timed by the clock, not by counting frames, so it costs the
  same on a fast machine.
- The counters say "once", "twice", "12 times".
- The log names no character.

### For people who build the mods

- One version and one build file for all the mods (`mods/Directory.Build.props`); the game folder comes from
  `Local.props` instead of a path in every project.
- The development helpers are behind `-p:DevTools=true`. A plain build, Debug or Release, is the mod as
  players get it: it no longer presses "Load" by itself or writes pictures.
- The scripts take `-Mod A,B` as written in their own examples, find the game the same way the builds do,
  and `package.ps1` also makes one zip of all the mods.

Not tried in the game for this release: the tags of Kills in Combat and Dungeon Completions (the combat
screen was not open during the test run), cancelling a scan half way, and the simulator's "From bank"
supplies and Fight button. The six mods load, the simulator, the item tooltips and the kept-open tooltip
were run.

## 0.2.0

For Melvor Idle 2 0.11.6-alpha.1 with Melvor Mod Loader 0.1.3. Combat Simulator and Item Sources are new
versions; the other four mods are unchanged at 0.1.0.

### Item Sources 0.2.0

- **Fixed, important**: hovering "Found in" or "Used in" on the item selected in the bank showed nothing.
  The bank hands its panel a stack of items rather than an item, and only the item was looked at. (The
  pictures of 0.1.0 were made through a development shortcut that did not go this way.)
- **Alt keeps a tooltip open**: press Alt while the game's item tooltip is up, anywhere in the game, and a
  copy of it stays where it is, with rows that can be hovered like the ones in the bank. Alt again, Esc or
  a click elsewhere closes it.
- The list is redrawn the way the game draws its own item tooltip: the name with a small tag, the fading
  line, groups with their skill's icon, and no wider than what it holds.
- It opens beside the whole item panel instead of over its icon.

### Combat Simulator 0.2.0

- **Where** is a list you tick: one area, several, a whole category, or nothing for everything. "Best for"
  uses it too, so a search can be kept to the areas you care about.
- **Spells**: when the weapon casts spells, choose which one to fight with; two spells are compared like two
  sets of equipment. With unlimited supplies the copy is handed the runes.
- **History**: the last ten scans of a character are kept on disk and can be looked at again, table and
  details, without simulating anything.
- **Faster**: up to four fights are simulated side by side (about one and a half times as fast; `Workers` in
  `settings.json` changes it).
- **Fixed, important**: every simulated fight left about 120 MB of memory behind until the game was closed,
  so a scan of everything could use tens of gigabytes. The game's settings kept each copy alive; the copy's
  subscriptions are now removed when its fight is over. Measured: 152 fights now grow the game by under
  1 GB, where 38 used to add 5 GB.
- A weapon with a single attack stance is no longer simulated "per stance" in Best for, and such results are
  shared between the two modes.
- Dungeons were run for the first time (two dungeons, an hour each) and give sensible numbers.
- The Fight button also selects the spell of the result, when the result was simulated with what is worn.

## 0.1.0

First release. For Melvor Idle 2 0.11.6-alpha.1 with Melvor Mod Loader 0.1.3.

- **Combat Simulator 0.1.0**: simulates fights by running the game's own combat on a copy of the character.
  Areas, dungeons or everything unlocked; saved loadouts and per-slot item swaps with a search; a "Best for"
  scan that ranks every unlocked fight for a skill; a comparison with the same fight in other equipment; a
  button that starts the selected fight.
- **Item Sources 0.1.0**: on the bank's item panel, what is behind "Found in" and "Used in": enemies and
  where they live, recipes, chests, thieving targets, shop purchases, with quantities and chances.
- **Recipe Rates 0.1.0**: XP per hour on every recipe of a skill's list, and the whole hour in the XP
  tooltip.
- **Combat Goals 0.1.0**: XP per hour and time to a level goal for every combat skill being trained.
- **Kills in Combat 0.1.0**: the kill count of the current enemy next to its name.
- **Dungeon Completions 0.1.0**: the completion count of each dungeon in the combat areas menu.

Known gaps in this release: the simulator's dungeon runs, its "from bank" supplies and the Fight button
were built and rendered but not exercised; the simulator's numbers were compared with the game once
(4,188 XP per hour simulated against 4,125 on the game's ten minute average).
