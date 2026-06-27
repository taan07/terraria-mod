# Placeholder Patch Notes

## Patch 1 - First Implementation and Item Balance Pass

This first implementation pass focuses on making several vanilla items feel more distinct, reducing a few dominant progression options, and adding a foundation for more expressive weapon effects.

### Magic Weapons

#### Aqua Scepter
- Reworked from a continuous gravity-affected stream into a charged water pulse spell.
- Holding use now charges the scepter before firing.
- Releasing early cancels the shot.
- The held scepter now shakes while charging, with reduced shake intensity from earlier test builds.
- Fires a high-speed water pulse that explodes on contact with enemies or blocks.
- Splash damage now decays sharply with distance from the impact center.
- Impact creates extra visual water debris and particles.
- Projectile breaks cobwebs.
- Updated tooltip to describe the new charge behavior.
- Current balance:
  - Damage: 49
  - Mana cost: 12
  - Use time: 38
  - Knockback: 6

#### Book of Skulls
- Reworked into a four-skull burst spell.
- Each cast fires four skulls in sequence.
- Skulls start in a tighter forward stream, then naturally branch into randomized arcs.
- Each skull gets independent curve timing, curve direction, homing delay, homing strength, speed, range, and lifetime.
- Skulls home toward nearby enemies after the initial arc.
- Added subtle red trails.
- Added custom drawing so skulls face their travel direction.
- Current balance:
  - Damage: 40
  - Mana cost: 22
  - Use time: 46
  - Knockback: 4

#### Demon Scythe
- Demon Scythe can now auto-fire.
- Projectile speed and acceleration cap remain close to vanilla after testing.
- The stationary windup period is shortened so the projectile starts moving sooner.

### Melee Weapons

#### Muramasa
- Adjusted base damage to 19.
- This replaces the earlier experimental 16-damage nerf.

#### Night's Edge
- Crafting recipe disabled for now.
- Existing Night's Edge items are preserved.
- Night's Edge recipes are disabled.

### Firearms

#### Global Gun Effects
- Added expanded firing effects for bullet weapons:
  - Muzzle flashes
  - Smoke
  - Sparks
  - Recoil
  - Screen shake
  - Casing ejection visuals
- Added per-category firing sounds for:
  - Handguns
  - Rifles
  - Shotguns
  - Miniguns
  - Musket
- Improved muzzle flash positioning so effects align with each weapon barrel more reliably.

#### Musket / Kar98k Direction
- Reworked the Musket toward a slower, harder-hitting Kar98k-style rifle.
- Added a custom firing sound.
- Added a timed rechamber animation.
- Added delayed casing ejection to line up with the rechamber audio.
- Auto-fire is disabled.
- Current balance:
  - Damage: 82
  - Crit chance: 20%
  - Use time: 96
  - Auto-fire: disabled
  - Shoot speed: 11

#### Flintlock Pistol
- Renamed to Cheetah.

#### Handgun
- Current balance:
  - Damage: 20
  - Crit chance: 12%

#### Sniper Rifle
- Set projectile velocity to 30.

#### Red Ryder
- Added to the Arms Dealer shop.

### Accessories

#### Shield of Cthulhu
- Reworked into a pure mobility accessory.
- No longer deals contact damage.
- No longer shows the Shield of Cthulhu pop-up visual while dashing.
- Uses the Shield of Cthulhu afterimage dash style instead of Tabi visuals.
- Dash distance is weaker than Tabi by itself.
- Equipping Shield of Cthulhu with Tabi or Master Ninja Gear now stacks into a longer combined dash.
- Updated tooltip to describe the new role.

#### Mana Flower
- Crafting recipe disabled for now.
- Existing Mana Flower items are preserved.
- Mana Flower recipes are disabled.

### Mana Progression

- Mana Crystals now require 10 Fallen Stars.
- Added support for expanding maximum mana beyond vanilla.
- Players can reach up to 400 mana through extra Mana Crystal usage.
- Added a second mana star row beside the original mana display.
- Minimap positioning shifts to account for the expanded mana HUD.

### Assets and Licensing

- Added GPL-3.0 licensing for the mod.
- Added notice documentation for borrowed/open-source-inspired gun effect assets.
- Added firearm sound and visual assets used by the gun effect system.

### Known Development Issue

- Terminal packaging on this macOS setup still fails when tModLoader tries to load `FNA3D`.
- C# compilation succeeds and produces `placeholder.dll`.
- In-game tModLoader testing remains the reliable verification path for now.
