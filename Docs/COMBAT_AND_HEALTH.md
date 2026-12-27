# Combat and health systems

## Components

- Add `Damageable` to an actor to provide health, damage, healing, revive and death events.
- Add `HitscanWeapon` to a weapon object. Assign an aim camera and optional muzzle; configure range, damage, fire rate, layer mask, magazine and reserve ammo.
- Add `HealthPickup` to a trigger pickup to restore health on contact.

## Controls

- Fire: Unity legacy Input Manager `Fire1` (usually left mouse button).
- Reload: `R`.
- Automatic/semi-automatic behavior is configured on the weapon component.

## Integration notes

The weapon ray originates at the center of the aim camera viewport. Damage is applied to the first hit object's parent chain. Put the player and weapon owner on layers excluded by `hitMask` to avoid self-hits. Subscribe to `AmmoChanged`, `Hit`, `HealthChanged` and `Died` to update HUD, audio, hit markers and respawn flow. This is a gameplay foundation, not a finished animation/audio/weapon presentation package.
