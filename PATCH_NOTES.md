# Placeholder Patch Notes

## Patch 2 - Spell and Firearm Reworks

### Magic
- Reworked Book of Skulls into a four-skull burst spell.
- Skulls now start in a tighter forward stream, then naturally branch into randomized arcs.
- Each skull has its own curve timing, curve direction, homing delay, homing strength, speed, and range.
- Skulls now home toward nearby enemies after their initial arc.
- Added subtle red skull trails and custom skull facing so the projectile points with its travel direction.
- Increased Book of Skulls base damage to 40, mana cost to 22, and cast time to 46.
- Demon Scythe can now auto-fire.
- Demon Scythe keeps its previous projectile speed, but its stationary windup ends sooner.

### Firearms
- Reworked the Musket toward a Kar98k-style rifle identity.
- Musket now deals 87 damage, has 20% base crit, higher bullet velocity, slower firing speed, and supports auto-fire.
- Added a custom musket firing sound and timed rechamber animation.
- Added delayed casing ejection for the musket to line up with the rechamber sound.
- Added gun firing effects: muzzle flashes, smoke, sparks, recoil, screen shake, and casing visuals.
- Added per-gun firing sound categories for handguns, rifles, shotguns, miniguns, and the musket.
- Improved muzzle flash positioning so blasts line up with each weapon barrel.
- Replaced the Flintlock Pistol sprite with the Cheetah Flintlock.
- Increased Sniper Rifle projectile velocity by 4x.

### Items and Progression
- Removed Night's Edge as an obtainable item.
- Removed Mana Flower as an obtainable item.
- Mana Crystals now require 10 Fallen Stars.
- Existing expanded mana support remains: players can push mana up to 400 with the extra mana row.

### Balance Cleanup
- Shield of Cthulhu remains a non-damaging mobility accessory.
- Shield of Cthulhu no longer shows the shield pop-up visual during dash.
- Shield of Cthulhu stacks with Tabi or Master Ninja Gear for an extended dash.

### Known Development Issue
- Terminal packaging on this macOS setup still fails when tModLoader tries to load `FNA3D`.
- C# compilation succeeds and produces `placeholder.dll`; in-game tModLoader testing remains the reliable path.
