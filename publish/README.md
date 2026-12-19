# Publishing

The mods are distributed on [Nexus Mods](https://www.nexusmods.com/games/melvoridle2/mods), where the Melvor
Mod Loader and the other Melvor Idle 2 mods live, and as zips on this repository's releases. Each mod is a
page of its own, so players take the ones they want; one more page holds all of them in a single zip.

## Before a release

1. All the mods share one version: set `<Version>` in `mods/Directory.Build.props` and turn `## Unreleased`
   in `CHANGELOG.md` into a `## <version>` entry (pull requests collect their lines under that heading).
   Nothing else holds a version number: `README.txt` and the texts in `nexus/` say `{version}`, and the
   packaging fills it in.
2. Run `.\tools\check-repo.ps1`.
3. Run `.\tools\package.ps1`. It builds every mod in Release and writes into `dist\`:
   - `<Mod>-<version>.zip` for each mod: `mods\<Mod>\<Mod>.dll` and `README.txt`, plus translated guides where available. Never the
     game's, Godot's or the loader's files.
   - `MelvorIdle2-QoL-Mods-<version>.zip`: all the mods in one zip.
   - `nexus\<Mod>.txt`: the page texts with the version filled in.
4. Try the zips the way a player gets them: close the game, extract them into the game folder, start the
   game, and read `MelvorModLoader.log`. (`.\tools\dev-cycle.ps1` builds with the development helpers; a
   zip never has them.)
5. When the game or the loader version the mods are made for has changed, set `GAME_VERSION` and
   `LOADER_VERSION` at the top of `tools/make-art.py`, run `python tools/make-art.py`, and write the same
   versions into the `alt` texts of the two version tags at the top of the main `README.md`.

## On GitHub

Tag the commit `v<version>` and attach every zip from `dist\` to a release, so the repository alone is
enough to install from. The release notes are the changelog entry, with the install steps under it.

## A mod's page on Nexus

The texts are in `dist\nexus\<Mod>.txt` after packaging: name, version, summary and a short description.
`Pack.txt` is the page of the all-in-one zip.

1. Add a mod to the Melvor Idle 2 section and paste the name and the summary. Author: Springs-Tea.
2. **Media**: the header is `dist\nexus\headers\<Mod>.png` (`python tools/nexus-headers.py` draws them from
   the README art); the gallery is the mod's pictures from `docs/img`.
3. Upload `dist\<Mod>-<version>.zip` as the main file, with the same version number.
4. Under **Requirements**, add **Melvor Mod Loader** (minimum 0.3.2) as a required file.
5. **The description is the mod's guide**, so the page says what its `README.md` says. Nexus shows a picture
   only from a web address: `nexus/images.json` holds, per page, the address each gallery picture got. After
   uploading a new picture, add its address there. Then run `python tools/nexus-pages.py`: it writes
   `dist\nexus\<Mod>.bbcode`; paste it into the description in source view. The numbers of the pages are at the
   top of the script, so the guides link to each other.
6. Under permissions, link this repository as the source.

For an update: upload the new zip as the main file with the new version, paste the changelog entry into the
page's changelog, and when a guide changed, run `tools/nexus-pages.py` again and paste the description.
