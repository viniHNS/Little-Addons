<div align="center">

# Little Addons

Little things for SPT 4.1.6: the Rusty Bucket helmet, the XT-15 "Juggernaut" stimulant, an oversized suppressor and a 30-round magazine for the ASh-12, a 14 inch barrel and a 15-round magazine for the Desert Eagle, a .50 AE armor-piercing round, the Colt .50 Beowulf rifle, two .458 SOCOM rifles and the Glock 20 in 10mm Auto. The ammo comes from Lots of Ammo.

![Version](https://img.shields.io/badge/version-3.0.0-orange?style=flat)
![SPT](https://img.shields.io/badge/SPT-4.1.6-blue?style=flat)
![WTT-CommonLib](https://img.shields.io/badge/WTT--CommonLib-3.0.6-purple?style=flat)
![Lots of Ammo](https://img.shields.io/badge/Lots%20of%20Ammo-2.0.0-red?style=flat)
![.NET](https://img.shields.io/badge/.NET-10-512BD4?style=flat&logo=dotnet)
![License](https://img.shields.io/badge/license-MIT-green?style=flat)

[Features](#features) · [Install](#install) · [Rusty Bucket](#rusty-bucket) · [XT-15](#xt-15-juggernaut) · [Suppressor](#ash-12-oversized-suppressor) · [ASh-12 30](#ash-12-30-round-magazine) · [Desert Eagle](#desert-eagle-356mm-barrel-and-15-round-magazine) · [.50 AE AP](#50-ae-ap) · [Other rounds](#other-rounds-on-sale) · [.50 Beowulf](#colt-50-beowulf) · [.458 SOCOM](#458-socom) · [Glock 20](#glock-20-10mm) · [Weapon tweaks](#weapon-tweaks) · [Ammo stacks](#ammo-stack-sizes) · [Build](#build-from-source)

</div>

---

## Features

- **Rusty Bucket**: a class 4 steel helmet that covers the whole head, sold by Jaeger.
- **XT-15 "Juggernaut"**: an experimental stimulant with a brutal comedown, sold by Therapist.
- **ASh-12 oversized suppressor**: a 12.7x55 can twice the size of the standard one, sold by Prapor.
- **ASh-12 30-round magazine**: the 20-round body carried ten rounds further along its curve, sold by Prapor.
- **Desert Eagle 356mm barrel and 15-round magazine**: a 14 inch .50 AE barrel and an extended magazine, both sold by Skier.
- **.50 AE AP**: a steel-penetrator round for every .50 AE gun, sold by Peacekeeper.
- **Other rounds on sale**: ten more Lots of Ammo loads for calibers the game already has (9x19, .357 Magnum, .300 Blackout, .338 Lapua, 7.62x51 and 5.56x45) and two M855 ammo boxes, sold by Mechanic, Jaeger, Skier and Peacekeeper.
- **Colt .50 Beowulf**: the big-bore AR-15 from 2.x is back, seven loads, five single-stack magazines and .50 muzzle devices and gas blocks, sold by Mechanic.
- **.458 SOCOM**: the Rock River Arms LAR-15M and the Wilson Combat Recon Tactical, each with its own upper, barrel and muzzle device, and six loads, sold by Mechanic.
- **Glock 20 10mm**: a 10mm Auto Glock, a 16 inch long slide and barrel, three magazines and four loads, sold by Mechanic.
- **Weapon tweaks**: a faster Vector 9x19, revolvers without the double action penalty and more muzzle devices and sights for the RPD, PKM, Kedr-B and Alpha Dog suppressor, each with a switch in `config.json`.
- **Ammo stack sizes**: the stack size of the rounds this mod sells can be set per caliber in `config.json`.
- **Three languages**: item names and descriptions in English, Brazilian Portuguese and Russian.

The rounds themselves (.50 AE AP, .50 Beowulf, .458 SOCOM, 10mm Auto and the ones under [Other rounds](#other-rounds-on-sale)) are items of [Lots of Ammo](https://github.com/viniHNS/Lots-of-Ammo), which this mod needs. Little Addons adds the guns and magazines that fire them and puts the rounds on sale.

Everything else from the 2.x releases (Glock 21, VKS Vykhlop, MP-700 and their ammo) is gone. The MP-700, the .700 Nitro Express rounds and the extra AA-12 muzzle adapters live on in [Make Shotguns Great Again](https://github.com/viniHNS/Make-Shotguns-Great-Again).

---

## Install

Install these two first:

- [WTT-CommonLib](https://github.com/WelcomeToThursday/WTT-CommonLib) **3.0.6** or newer (3.0.x)
- [Lots of Ammo](https://github.com/viniHNS/Lots-of-Ammo) **2.0.0** or newer (2.0.x)

Then extract `LittleAddons.zip` into your SPT game folder:

```
<game folder>/
└── SPT_Runtime/user/mods/LittleAddons/
    ├── LittleAddons.dll
    ├── bundles.json
    ├── config.json                 weapon tweaks and ammo stack sizes
    ├── bundles/                    46 bundles: models, textures and sounds
    │   └── assets/content/weapons/deagle/   Desert Eagle animation container
    └── db/
        ├── CustomBuffs/xt15.json
        ├── CustomItems/bucket.json, xt15.json, silencer_ash12_oversized.json, mag_ash12_30.json,
        │                barrel_deagle_356mm.json, mag_deagle_15.json,
        │                beowulf_mags.json, beowulf_muzzles.json, beowulf_weapon.json,
        │                socom458_parts.json, socom458_weapons.json, glock20_weapon.json
        ├── CustomWeaponPresets/beowulf.json, socom458.json, glock20.json
        ├── CustomAssortSchemes/beowulf.json, socom458.json, glock20.json, ammo.json
        └── CustomLocales/en.json, po.json, ru.json
```

The mod is server-only; there is no BepInEx plugin.

> Without Lots of Ammo the server refuses to load this mod.

> Coming from a 2.x release? That version was written for SPT 3.x and does not run on 4.1. The bucket, the XT-15 and the .50 Beowulf rifle, parts, 10-round magazine and FMJ, HP and Hydra-Shok rounds keep their item ids, so a migrated profile keeps them. A profile that still holds one of the removed guns or rounds fails SPT's validation, so sell or drop those items before migrating.

---

## Rusty Bucket

| | |
|---|---|
| Slot | Headwear, 2×2, 3.1 kg |
| Armor | Class 4, 35 durability, armored steel, 9% blunt throughput, repairable |
| Protects | Top of the head, ears and jaw. The eyes are not covered: that is where the slit is |
| Penalties | -7% speed, -20 ergonomics, low hearing penalty |
| Visor | The bucket's slit narrows your view like a face shield |
| Conflicts with | Tagilla's welding masks |
| Sold by | **Jaeger**, loyalty level 2, 28,956 ₽ (999 per restock) |
| Handbook and flea price | 28,956 ₽ |

---

## XT-15 "Juggernaut"

Single-use injector, 2 seconds to apply. It fits the Injector case and every secure container.

**On use**

- Removes pain for about 6 minutes, heals fractures and restores destroyed limbs (like surgery, with a 62–73% HP penalty).
- Stops all bleeding for 3 minutes and works as an antidote for 2 minutes.
- Strong health regeneration for 30 seconds.

**For 5 minutes**

- Endurance and Strength skills +20.
- Max stamina +30, stamina regeneration +3.
- Carry weight +78%.
- Body temperature -4; tunnel vision for the first 20 seconds; hydration drain from the second minute on.

**Comedown** (starts after 5 minutes)

- Pain and hand tremor for 9 minutes.
- Tunnel vision for about 5 minutes.
- Body temperature +6 for about 9 minutes.
- Health skill -20 for 1 minute; energy drain for 3 minutes.

| | |
|---|---|
| Sold by | **Therapist**, loyalty level 3, 245,685 ₽ (6 per restock) |
| Handbook and flea price | 326,541 ₽ |

---

## ASh-12 Oversized Suppressor

| | |
|---|---|
| Fits | ASh-12 12.7x55 muzzle slot |
| Size | 3×1 in the stash, adds 2 cells to the rifle's length; 4.5 kg |
| Stats | Loudness -22, recoil -17%, ergonomics -30, velocity +1.2%, durability burn ×1.5 (standard can: -15, -13%, -21, +0.7%, ×1.45) |
| Sold by | **Prapor**, loyalty level 3, 54,000 ₽ (2 per restock) |
| Handbook / flea price | 49,500 ₽ / 32,000 ₽ |

---

## ASh-12 30-round Magazine

| | |
|---|---|
| Fits | ASh-12 12.7x55 magazine well, loads the three 12.7x55 rounds |
| Size | 1×3 in the stash, extends one cell below the rifle; 0.65 kg |
| Stats | Ergonomics -11, 24% malfunction chance, load and unload 30% slower, check 10% slower (20-round: -7, 18.8%, 15%, 0) |
| Sold by | **Prapor**, loyalty level 4, 41,500 ₽ (3 per restock) |
| Handbook / flea price | 27,500 ₽ / 46,000 ₽ |

---

## Desert Eagle 356mm Barrel and 15-round Magazine

| | |
|---|---|
| Fits | Desert Eagle Mk XIX and L6 .50 AE (standard and WTS) barrel slot |
| Size | 2×1 in the stash, makes the pistol one cell longer; 0.95 kg |
| Stats | Velocity +12%, recoil -8%, accuracy +4%, ergonomics -12, heat ×0.92, cooling ×0.98 (152mm barrel: 0, -3%, +2%, -4, ×1.056, ×1.087) |
| Sold by | **Skier**, loyalty level 2, 34,900 ₽ (3 per restock) |
| Handbook / flea price | 18,900 ₽ / 24,500 ₽ |

**15-round magazine**

| | |
|---|---|
| Fits | Every .50 AE Desert Eagle (Mk XIX, L6, L6 WTS and L5) |
| Size | 1×2 in the stash, extends one cell below the pistol; 0.33 kg |
| Stats | Ergonomics -5, 9% malfunction chance, load and check times as the standard magazine (7-round: -1, 4%) |
| Sold by | **Skier**, loyalty level 2, 14,900 ₽ (5 per restock) |
| Handbook / flea price | 6,900 ₽ / 21,000 ₽ |

---

## .50 AE AP

The round is an item of Lots of Ammo; this mod sells it.

| | .50 AE AP | .50 AE FMJ (game) |
|---|---|---|
| Damage | 70 | 85 |
| Penetration | 50 | 40 |
| Armor damage | 65% | 50% |
| Velocity | 470 m/s | 440 m/s |
| Accuracy / recoil | -5% / +15% | 0 / +10% |
| Fragmentation | 2% | 1% |
| Durability burn, heat | ×2.0, ×2.5 | ×1.7, ×2.38 |

| | |
|---|---|
| Loads into | Everything that takes the .50 AE FMJ |
| Sold by | **Peacekeeper**, loyalty level 4, $10 (100 per restock) |
| Handbook / flea price | 1,150 ₽ / 1,550 ₽ |
| Found in | Loose ammo spawns on every map |

---

## Other Rounds on Sale

More Lots of Ammo items for calibers the game already has. Each one loads into everything that takes the game's rounds of the same caliber.

| Round | Damage / penetration | Sold by |
|---|---|---|
| 9x19mm Tula | 63 / 15 | **Mechanic**, LL2, 60 ₽ (1000 per restock) |
| 9x19mm Soft Point (SP) | 68 / 13 | **Mechanic**, LL2, 90 ₽ (500 per restock) |
| 9x19mm Hornady Critical Defense FTX® | 78 / 10 | **Mechanic**, LL3, 250 ₽ (120 per restock) |
| 9x19mm Federal HST | 80 / 15 | **Mechanic**, LL3, 300 ₽ (120 per restock) |
| .357 Magnum FMJ +P+ | 71 / 40 | **Jaeger**, LL4, 250 ₽ (60 per restock) |
| .300 Blackout TCX | 98 / 10 | **Jaeger**, LL1, 140 ₽ (500 per restock) |
| .300 Blackout TAC-TX | 80 / 25 | **Skier**, LL3, 280 ₽ (150 per restock) |
| .338 Lapua Magnum SP | 168 / 25 | **Jaeger**, LL3, 800 ₽ (60 per restock) |
| 7.62x51mm M118LR Match | 88 / 33 | **Jaeger**, LL3, 280 ₽ (100 per restock) |
| 5.56x45mm Polymer Case | 54 / 31 | **Peacekeeper**, LL3, $2 (600 per restock) |
| 5.56x45mm M855 Ammo Can (420 pcs) | game M855 | **Peacekeeper**, LL3, $640 (3 per restock) |
| 5.56x45mm M855 Ammo Box (1200 pcs) | game M855 | **Peacekeeper**, LL3, $1,780 (1 per restock) |

---

## Colt .50 Beowulf

| | |
|---|---|
| Rifle | Semi and full auto, 800 rpm, recoil 205 up / 520 back (M4A1: 119 / 342) |
| Sold by | **Mechanic**, loyalty level 3, 189,000 ₽, assembled (2 per restock) |
| Parts | Alexander Arms .50 upper 39,987 ₽, 18" barrel 18,026 ₽ (3 per restock), Alexander Arms 15.8" handguard 54,783 ₽, all Mechanic LL3 |
| Barrel | 18 inch (457 mm), 12.9 mm bore, 3/4"-24 muzzle thread and .875" gas journal; 2.4 MOA, buckshot spread 1.6 for the canister load |

### Muzzle devices and gas blocks

| Part | Mechanic |
|---|---|
| Colt USGI A2 .50 flash hider | LL3, 1,900 ₽ |
| Delta-Tek DTK .50 muzzle brake | LL3, 11,900 ₽ |
| TROY Claymore .50 muzzle brake | LL4, 9,800 ₽ |
| Bulletec ST-6012 .50 muzzle brake | LL4, 16,900 ₽ |
| MK12 Low Profile .50 gas block | LL3, 6,741 ₽ |
| Windham Weaponry Rail .50 gas block | LL3, 6,200 ₽ |
| Ballistic Advantage Lo-Pro .50 gas block | LL3, 8,300 ₽ |
| JP Enterprises Gas System-5B .50 | LL4, 9,500 ₽ |

### Ammo

The seven loads are items of Lots of Ammo, sold here by Mechanic.

| | FMJ | HP | Hydra-Shok | FTX | Xtreme Penetrator | AP | Canister |
|---|---|---|---|---|---|---|---|
| Damage | 114 | 140 | 128 | 122 | 112 | 96 | 8 × 30 |
| Penetration | 27 | 9 | 15 | 20 | 35 | 46 | 3 |
| Armor damage | 52% | 30% | 36% | 42% | 58% | 66% | 24% |
| Velocity | 560 m/s | 541 m/s | 550 m/s | 546 m/s | 541 m/s | 540 m/s | 420 m/s |
| Bullet | 350 gr flat point | 350 gr hollow point | hollow point with centre post | 300 gr Hornady FTX, red polymer tip | 350 gr Lehigh, solid copper, fluted | steel arrowhead | polymer cage, 8 lead balls |
| Head stamp | -ALEX-A .50 BEO | \*-\* 12.7x42mm (Starline) | FEDERAL 50 BEOWULF, nickel case | -ALEX-A .50 BEO | \*-\* 12.7x42mm (Starline) | \*-\* 12.7x42mm (Starline) | VINI 12.7x42mm |
| Mechanic | LL3, 654 ₽ | LL3, 601 ₽ | LL3, 628 ₽ | LL3, 760 ₽ | LL4, 1,350 ₽ (150 per restock) | LL4, 1,250 ₽ (120 per restock) | LL3, 520 ₽ |

### Magazines

The .50 Beowulf feeds in a single column from standard AR-15 magazine bodies, so each one holds about a third of its 5.56 count.

| Magazine | Rounds | Mechanic |
|---|---|---|
| Colt STANAG | 10 | LL3, 2,399 ₽ |
| Magpul PMAG 10 GEN M3 | 4 | LL2, 1,900 ₽ |
| Magpul PMAG 20 GEN M3 | 7 | LL2, 2,600 ₽ |
| Magpul PMAG 30 GEN M3 | 10 | LL3, 2,900 ₽ |
| Magpul PMAG 40 GEN M3 | 13 | LL4, 5,200 ₽ |

The same five magazines and four gas blocks fit the .458 SOCOM rifles.

---

## .458 SOCOM

| | Rock River Arms LAR-15M | Wilson Combat Recon Tactical |
|---|---|---|
| Rifle | Semi and full auto, 750 rpm, recoil 198 up / 505 back | Semi and full auto, 750 rpm, recoil 212 up / 535 back |
| Sold by | **Mechanic**, loyalty level 3, 172,000 ₽, assembled (2 per restock) | **Mechanic**, loyalty level 4, 245,000 ₽, assembled (1 per restock) |
| Upper | Rock River Arms A4, LL3, 34,900 ₽ | Wilson Combat billet, LL4, 51,900 ₽ |
| Barrel | 16 inch bull barrel, 2.4 MOA, LL3, 19,400 ₽ (3 per restock) | 16 inch match barrel, 1.7 MOA, LL4, 27,400 ₽ (3 per restock) |
| Muzzle device | Rock River Arms Operator muzzle brake, LL3, 13,500 ₽ | Wilson Combat Q-Comp compensator, LL4, 9,900 ₽ |

Either upper takes either barrel, and each rifle takes either upper. The muzzle devices are cut for their own barrel: the Operator only goes on the Rock River barrel and the Q-Comp only on the Wilson one. Both barrels also take the SilencerCo Hybrid 46 .458 SOCOM Direct Thread Mount adapter (Mechanic LL3, 4,900 ₽), for the SilencerCo Hybrid 46 suppressor.

Magazines and gas blocks are the ones of the .50 Beowulf.

### Ammo

The six loads are items of Lots of Ammo, sold here by Mechanic.

| | FMJ | HP | SP | MFX | Controlled Fracturing | Xtreme Penetrator |
|---|---|---|---|---|---|---|
| Damage | 106 | 130 | 118 | 110 | 124 | 104 |
| Penetration | 31 | 10 | 19 | 25 | 14 | 39 |
| Armor damage | 50% | 28% | 38% | 44% | 32% | 60% |
| Velocity | 503 m/s | 579 m/s | 511 m/s | 564 m/s | 518 m/s | 561 m/s |
| Bullet | Underwood 350 gr flat nose | Underwood 300 gr Hornady hollow point | Wilson Combat 350 gr Hornady soft point | Wilson Combat 250 gr Hornady MonoFlex, copper alloy with a polymer tip | Wilson Combat 300 gr Lehigh, nose breaks into fragments | Underwood 302 gr Lehigh, solid copper, fluted |
| Mechanic | LL3, 610 ₽ | LL3, 570 ₽ | LL3, 600 ₽ | LL3, 760 ₽ | LL4, 890 ₽ (200 per restock) | LL4, 1,290 ₽ (150 per restock) |

---

## Glock 20 10mm

| | |
|---|---|
| Pistol | Semi-auto, recoil 476 up / 372 back (Glock 17: 311 / 260; M1911A1 .45: 451 / 355) |
| Sold by | **Mechanic**, loyalty level 2, 36,500 ₽, assembled with the factory slide, 117mm barrel, sights and a 15-round magazine (2 per restock) |

### Slides and barrels

| Part | Mechanic | Notes |
|---|---|---|
| Glock 20 pistol slide | LL2, 7,400 ₽ | Roll-marked `20 AUSTRIA 10mm Auto` |
| Glock 20 16 inch long slide | LL3, 46,000 ₽ (2 per restock) | One-piece slide over the 16 inch barrel, with the recoil spring housing running its whole length and the front sight at the muzzle. 5×1 in the stash, 1.05 kg, ergonomics -14, recoil -9%. Only works with the 16 inch barrel |
| Glock 20 10mm 117mm barrel | LL2, 5,200 ₽ | Factory barrel, `10mm Auto` on the hood |
| Glock 20 10mm Lone Wolf AlphaWolf threaded barrel | LL3, 11,800 ₽ | Takes the .45 SilencerCo Omega 45k on its piston mount (and the Oil Filter Suppressor of Cursed Things, if installed) |
| Glock 20 10mm 406mm threaded barrel | LL3, 31,500 ₽ (2 per restock) | 16 inches: sticks far out of the standard slide, or sits inside the long slide. 4×1 in the stash, 0.62 kg, velocity +14%, recoil -7%, ergonomics -16 |

### Magazines

| Magazine | Rounds | Mechanic |
|---|---|---|
| Glock 10mm 10-round magazine | 10 | LL2, 1,800 ₽ |
| Glock 10mm 15-round magazine | 15 | LL2, 2,600 ₽ |
| Glock 10mm KRISS MagEx2 G20 33-round magazine | 33 | LL3, 9,800 ₽ (4 per restock) |

The 33-round one is the factory magazine with the KRISS MagEx2 extension kit (15 + 18): 1×2 in the stash, with the long-magazine reload.

### Ammo

The four loads are items of Lots of Ammo, sold here by Mechanic.

| | FMJ | XTP JHP | Xtreme Penetrator | AP |
|---|---|---|---|---|
| Damage | 75 | 95 | 64 | 60 |
| Penetration | 28 | 14 | 33 | 42 |
| Armor damage | 42% | 28% | 48% | 56% |
| Velocity | 355 m/s | 389 m/s | 457 m/s | 410 m/s |
| Bullet | S&B 180 gr flat nose | Hornady 180 gr XTP hollow point | Underwood 140 gr Lehigh, solid copper with a cross-shaped nose | steel cone in a short jacket |
| Case | Brass | Brass | Nickel-plated | Brass |
| Mechanic | LL2, 170 ₽ | LL2, 210 ₽ | LL3, 520 ₽ | LL4, 790 ₽ (150 per restock) |

---

## Weapon Tweaks

Each tweak has a switch in `SPT_Runtime/user/mods/LittleAddons/config.json`. Restart the server after changing it.

| Option | Default | What it does |
|---|---|---|
| `vector9x19FireRate` | `true` | KRISS Vector 9x19 fires at `vector9x19Rpm` instead of 950 RPM |
| `vector9x19Rpm` | `1100` | The fire rate used by the option above |
| `revolversNoDoubleActionPenalty` | `true` | RSh-12, Chiappa Rhino 200DS 9x19, Chiappa Rhino 50DS .357 and MTs-255-12: no accuracy penalty when firing double action |
| `rpdMuzzleDevices` | `true` | RPD 520mm and sawed-off barrels take 16 more muzzle devices and suppressors |
| `pkmMuzzleDevices` | `true` | PKM 658mm barrel takes 8 more muzzle devices |
| `kedrMuzzleDevices` | `true` | PP-91-01 Kedr-B threaded adapter takes 12 more 9x19 muzzle devices and suppressors |
| `alphaDogSights` | `true` | Alpha Dog Alpha 9 suppressor: its sight mount takes 70 more sights |
| `debug` | `false` | Logs what each tweak changed at startup |

The items the mod adds have no switch: a profile that owns one would break if it disappeared.

---

## Ammo Stack Sizes

The .50 Beowulf, .458 SOCOM and 10mm Auto are calibers the game does not have, so mods that change the stack size of the game's ammo usually skip them. Set them here instead: `ammoStackSizes` in `config.json` has one value per caliber, like the game does.

```json
"ammoStackSizes": {
  ".50 Beowulf": 30,
  ".458 SOCOM": 30,
  "10mm Auto": 50
}
```

| Caliber | Rounds it changes | Stack size it ships with |
|---|---|---|
| `.50 Beowulf` | The seven .50 Beowulf loads | 30 |
| `.458 SOCOM` | The six .458 SOCOM loads | 30 |
| `10mm Auto` | The four 10mm Auto loads | 50 |

Change the number and restart the server. A caliber you remove from the list keeps its own stack size. The .50 AE AP is not here: .50 AE is a caliber of the game.

---

## Build from Source

**Requirements:** .NET 10 SDK and an SPT 4.1.6 install with WTT-CommonLib and Lots of Ammo.

```sh
dotnet build LittleAddons.sln -c Release
```

A Release build creates `LittleAddons.zip` in the solution folder.

> The project copies its output into `D:\Jogos\SPT4.1\SPT_Runtime\user\mods` for testing. Change `SptModsDir` in `Server/LittleAddons.csproj` to your own SPT folder. Close the SPT server before building, or the copy fails because the DLL is in use.

### Project Structure

```
Little-Addons/
├── LittleAddons.sln
└── Server/                         .NET 10 server mod
    ├── Mod.cs                      mod metadata
    ├── LittleAddonsLoader.cs       loads the data below through WTT-CommonLib
    ├── ModConfig.cs                reads config.json
    ├── WeaponTweaks.cs             the weapon tweaks, one switch each
    ├── AmmoStackSizes.cs           stack size of the rounds, from config.json
    ├── Glock20MuzzleFilter.cs      muzzle devices of the threaded 10mm barrels
    ├── Socom458DtmFilter.cs        suppressor of the .458 SOCOM direct thread mount
    ├── config.json                 weapon tweaks and ammo stack sizes
    ├── bundles.json                bundle manifest read by the SPT server
    ├── bundles/                    models and textures of every item, the shot sounds and weapon containers of
    │                               the .50 Beowulf, the .458 SOCOM rifles and the Glock 20, and the Desert Eagle
    │                               animation container (assets/content/weapons/deagle/)
    └── db/
        ├── CustomBuffs/xt15.json   XT-15 effects
        ├── CustomItems/            items, their names in three languages, prices and trader offers
        ├── CustomWeaponPresets/    default builds of the .50 Beowulf, the .458 SOCOM rifles and the Glock 20
        ├── CustomAssortSchemes/    the assembled rifles and pistol sold by Mechanic, and the offers of the
        │                           rounds that come from Lots of Ammo (ammo.json)
        └── CustomLocales/          preset names (en, po, ru)
```

---

## Resources

| Resource | URL |
|---|---|
| SPT Server C# | https://github.com/SP-Tushonka/server-csharp |
| Server Mod Examples | https://github.com/SP-Tushonka/server-mod-examples |
| SPT Wiki — Modding Resources | https://wiki.sp-tushonka.com/en/modding/Modding_Resources |
| WTT-CommonLib | https://github.com/WelcomeToThursday/WTT-CommonLib |

## License

This mod is licensed under the [MIT License](LICENSE).
