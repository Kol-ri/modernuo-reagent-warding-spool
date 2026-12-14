# Reagent Warding Spool (ModernUO)

A small custom item for [ModernUO](https://github.com/modernuo/ModernUO) shards.

Tailors craft a **reagent warding spool**. Double-click it in your backpack and target an
**exceptional** piece of clothing or armour (not a shield), also in your backpack. That piece gets
**20% Lower Reagent Cost**. Five warded pieces give 100% LRC. The spool is used up.

- An item that already has 20% LRC or more is refused.
- Warding sets LRC to 20; it doesn't add to LRC the item already had.
- Spell LRC is a percentage roll, so anything at or over 100% simply acts as 100%.

## Recipe

You need Tailoring 90 or higher (it's guaranteed at 115). 
| Material Required | Quantity |
|---|---|
| Cloth | 10 | 
| Black Pearl | 10 | 
| Bloodmoss | 10 | 
| Garlic | 10 | 
| Ginseng | 10 | 
| Mandrake Root | 10 | 
| Nightshade | 10 | 
| Sulfurous Ash | 10 | 
| Spider's Silk | 10 | 

Double-click a sewing kit and open Miscellaneous.
Pick reagent warding spool.

To use it, double-click the spool and target an exceptional piece of clothing or armour in your pack (not a shield). That piece gets 20% LRC.

## Install

1. Copy `Projects/UOContent/Items/Custom/ReagentWardingSpool.cs` and
   `Projects/UOContent/Migrations/Server.Items.ReagentWardingSpool.v0.json` into the same paths in
   your ModernUO tree.
2. Add the recipe to `Projects/UOContent/Engines/Craft/DefTailoring.cs`, either with
   `git apply reagent-warding-spool.patch` from your ModernUO root, or by pasting the
   `AddCraft`/`AddRes` block from the patch into `InitCraftList()` by hand (after the Oil Cloth entry).
3. Rebuild and restart the server.

Written for a ModernUO shard running up to Endless Journey (AOS attributes required).

## Licence

GPL v3, the same as ModernUO. See [LICENSE](LICENSE).
