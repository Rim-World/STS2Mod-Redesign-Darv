English | [中文](README.zh.md)

# If you like this mod, welcome to check out my other mods. They might be helpful to you.

## 1\. Design Goals

After the beta 0.111.0 update, Darv would occasionally offer three options that were almost worthless or overly punishing.

This mod has three design goals:

1. Reduce the chance of Darv offering three useless options at once;
2. Bring in more fun and powerful Boss relics from Slay the Spire 1;
3. Categorize Darv's relics: all Option 2 relics come with additional cost (Snecko Eye?); Option 3 keeps the vanilla 50% Dusty Tome; Option 1 contains all the remaining relics.

## 2\. Main Features

This mod redesigns the three options of Ancient Darv. It affects the five base characters in every supported environment, and also The Fool when running on 0.115.0 after preflight.

**Option 1**: Runic Pyramid is checked first at a 20% chance; if it misses, the chance is split evenly among Astrolabe / Black Star / Empty Cage / Pandora's Box / Calling Bell.

**Option 2**: Runic Pyramid is checked first at a 20% chance (only if Option 1 did not roll the Pyramid); if it misses, the chance is split evenly among Sozu / Ectoplasm / Philosopher's Stone / Velvet Choker / Snecko Eye.

**Option 3**: Dusty Tome at 50% / character relic pool at 50% (evenly random within the pool).

Runic Pyramid never appears in both Option 1 and Option 2 at the same time, with a combined chance of about 36%.

The character relic pool is as follows:
- Ironclad: Runic Cube, Mark of Pain (25% each)
- Silent: Hovering Kite, Wrist Blade (25% each)
- Defect: Nuclear Battery, Inserter (25% each)
- Regent: Ancient Lunar Pastry, Ancient Mini Regent, Ancient Orange Dough (~16.7% each)
- Necrobinder: Ancient Bookmark, Ancient Big Hat, Ancient Ivory Tile (~16.7% each)
- The Fool (0.115.0): Ancient Conductor's Baton, Ancient Fertilizer, Ancient Twine (~16.7% each)

The six relics for the Ironclad, Silent and Defect all come from Slay the Spire 1. The nine new Ancient relics for the Regent/Necrobinder/The Fool are upgraded versions of their Rare relics. The Fool effects: Ancient Conductor's Baton makes you take 30% less attack damage until your next turn while you hold at least two Melodies; Ancient Fertilizer grants 1 Strength, 2 Block, and 3 Aim whenever you create a Sadness or Joy; Ancient Twine grants 1 Energy and 5 Block whenever you Dislodge an Arrow. The other effects are:

- Ancient Lunar Pastry: At the end of your turn, gain 2 Stars.
- Ancient Mini Regent: Each turn, the first time you gain Stars and the first time you spend Stars, gain 1 Strength, 2 Vigor, and 3 Block.
- Ancient Orange Dough: At the start of each combat, add 3 random upgraded Colorless cards to your hand.
- Ancient Bookmark: At the end of your turn, a random Retained card costs 1 less for the rest of this combat.
- Ancient Big Hat: At the start of each combat, add 3 random upgraded Ethereal cards to your hand.
- Ancient Ivory Tile: Whenever you play a card that costs 2 or more energy, gain 1 Energy.

## 3\. Other Features & Details

You can configure this mod on the RitsuLib settings page; settings can only be saved by clicking the "Save and Quit the Game" button at the very bottom.

1. You can toggle each character individually; the 0.115.0 runtime also shows The Fool toggle after preflight. When disabled, all three Darv options for that character return to the vanilla effects and probabilities.
2. You can swap the Ironclad's Mark of Pain with the Defect's Nuclear Battery. This option exists because the Ironclad's status-card system in STS1 was ported to the Defect in STS2.
3. You can set whether Snecko Eye appears in a character's Darv Option 2. This option exists because Snecko Eye clearly fits the Regent very poorly: his expensive cards are expensive in star cost rather than energy cost.

**Mutual-exclusion rule**: For the Regent, Necrobinder, and The Fool, once you own a certain Rare relic, its Ancient counterpart no longer appears in Darv's Option 3; conversely, once you obtain an Ancient relic, its Rare counterpart will no longer reappear from chests, shops, combat rewards, or events for the rest of the run.

If you own all three Rare relics, Darv's Option 3 becomes 100% Dusty Tome. (This scenario is almost impossible in practice.)

## 4\. Impact (Based on My Understanding of the Game)

Runic Pyramid's overall chance is raised to 36%, compared to 31.25% in the historical 0.107.x and about 25% in 0.111.0;

Originally, Sozu and Ectoplasm could only appear in Act 2. They can now also appear in Act 3 , with their negative effects significantly reduced.

The six relics ported from STS1 mostly perform significantly better in STS2 than in STS1, and the nine newly designed Ancient relics are extremely versatile, so it is no longer possible to be offered three useless options.

Darv may still not be the most powerful Ancient, but now he at least reaches the average level of the Ancients.

Save-file impact: past run records are unaffected; in new runs, once this mod is disabled, the relics it adds are no longer available and the run data is handled by the normal game mechanics.

## 5\. Language & Environment & Version

This mod supports 14 languages: eng, zhs, zht, deu, esp, fra, ind, ita, jpn, kor, pol, ptb, rus, spa.

This mod depends on the base mod RitsuLib (minimum version 0.6.19).

1.3.0 is a single package for 0.111.1 and 0.115.0 and includes The Fool settings and three Ancient relics. 1.3.0 changes the Fool gate to numeric version >=0.115.0 and adds game API plus optional-assembly preflight; if preflight fails, Fool content stays hidden. 0.111.1 does not load the optional Fool assembly; 0.115.0 preloads it through `extra_dlls`, and the main assembly reuses it and registers it after preflight. 0.107 and 0.113 are no longer supported. The 1.2.7 review fixes remain: settings save failure now rolls back the on-disk settings; the pending-reset patch is required; release builds omit PDBs and pck source files; Polish star icon fixed; build instructions run from the repository root. It also keeps the 1.2.5 fixes: Hovering Kite resets before turn-start discard; settings stay open when the save cannot be verified; Ancient icons keep one direction in events, hover and the acquire animation; the Snecko row survives settings-page rebuilds and language changes; required-patch failure disables all custom gameplay entries together; Pandora's Box is removed when a modifier clears the starting deck; a Fool catalogue append failure keeps the main 24 entries; Traditional and Simplified Chinese use the official 0.115 terms; and the build script accepts reference directories relative to the repository root. The RitsuLib minimum remains 0.6.19.

The Fool uses a numeric version gate and preflight; the other content still requires a compatibility check after major API or content updates. Preflight covers type and signature presence, not gameplay semantics.

## 6\. Implementation & Compatibility

This mod is implemented on the RitsuLib patcher framework (Harmony patches): it replaces Darv's option generation, the enumeration and display of the collection subcategory, and the settings page and saving.

The art assets of the six STS1 relics are cropped to fit STS2; the nine custom Ancient relics reuse official assets. The Fool's three Ancient icons are rendered at 180 degrees; the older six are horizontally mirrored.

Known limitations: multiplayer compatibility has not been carefully tested; characters other than the five base characters and The Fool (mod characters and future new characters) automatically fall back to the vanilla Darv logic.

Compatibility is not guaranteed with pirated copies, modified versions, mobile versions, outdated versions, niche mods, or secondary mods.

## 7\. Credits

This mod was made with Deepseek Harness (WebUI) + DeepSeek V4 Flash (0731 GA). Thanks to Saint Liang.

Thanks to the Slay the Spire 2 team for their efforts to make modding easier for players.

Thanks to the BaseLib and RitsuLib developers for their open-source implementations and documentation.

## 8\. Open-Source Repository & Contact

Open-source repository: https://github.com/Rim-World/STS2Mod-Redesign-Darv

Feel free to leave your comments and feedback in the comment section.
