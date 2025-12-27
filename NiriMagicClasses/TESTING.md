# NiriMagicClasses - Testing Guide

## ⚠️ IMPORTANT: Sandbox Mode Issue

**Sandbox mode does NOT work correctly with this mod!**

The sandbox mode uses a different card acquisition system that doesn't trigger `OnAddCard`, which means:
- Cards won't apply their effects
- Logs won't appear
- Prism orbitals won't spawn

### ✅ How to Test Properly

Use **one of these modes**:
1. **Local 2P Mode**: Press a button on a second controller or keyboard
2. **Online Mode**: Invite a friend or create a private lobby
3. **Quick Play**: Normal game mode with bots

---

## Quick Start

### Build & Deploy
```bash
cd C:\Users\fumiy\prj\ROUNDS_MOD\NiriMagicClasses
dotnet build
```
DLL is automatically copied to: `C:\Users\fumiy\AppData\Roaming\r2modmanPlus-local\ROUNDS\profiles\Default\BepInEx\plugins\NiriMagicClasses\`

### Launch Game
1. Open r2modman
2. Select ROUNDS profile: **Default**
3. Click "Start Modded"

---

## Fire Class Testing

### 🔥 Base Fire Cards (4 cards)

#### 1. Fire Mage (Common)
- **Effect**: Red bullets with 3s burn (2% max HP/sec)
- **Stats**: -20% damage
- **Test**: Shoot enemy, verify orange burn effect appears and ticks damage

#### 2. Spread Fire (Uncommon)
- **Effect**: +2s burn duration
- **Stats**: -25% damage
- **Test**: With Fire Mage, burn should last 5s total

#### 3. Radiation (Uncommon)
- **Effect**: Rapid fire
- **Stats**: +7 ammo, +40% attack speed
- **Test**: Verify faster shooting and more bullets

#### 4. Intense Burn (Uncommon)
- **Effect**: +5s burn duration
- **Stats**: -30% damage
- **Test**: With Fire Mage, burn should last 8s total

---

## Prism Evolution Testing

### ✨ Evolution Card

#### Prism Evolution (Uncommon)
- **Effect**: 3 orbiting prisms appear around player
- **Mechanic**: Your bullets hitting prisms spawn 7 rainbow beams (7% bullet damage each) in opposite direction
- **Test Steps**:
  1. Take Fire Mage + Prism Evolution
  2. Observe 3 prisms orbiting your character
  3. Shoot your prisms - should spawn 7-color rainbow beams
  4. Verify beams damage enemy

### 🌈 Prism Class Cards (4 cards)

#### 1. Light Ray (Common)
- **Effect**: +50% bullet speed
- **Test**: Bullets move faster to prisms

#### 2. Refraction (Uncommon)
- **Effect**: +2 prisms, +30% orbit speed
- **Test**: Should have 5 total prisms, faster rotation

#### 3. Spectrum (Uncommon)
- **Effect**: +5% rainbow beam damage, +0.3s beam duration
- **Test**: Beams should be stronger and last longer

#### 4. Crystal Lens (Rare)
- **Effect**: +3 prisms, +8% beam damage, +50% orbit size, +2 reflects, +20% damage
- **Test**: Should have 8+ prisms in larger orbit, much stronger beams

---

## Card Progression Testing

### Typical Progression
1. **Start**: Take Fire Mage (base class)
2. **Build**: Add Spread Fire or Radiation
3. **Evolve**: Take Prism Evolution (blocks further Fire base cards)
4. **Enhance**: Take Prism cards (Light Ray, Refraction, etc.)

### Important Mechanics
- ✅ Burn does NOT stack, only extends duration
- ✅ Prism only reacts to YOUR bullets (not enemy bullets)
- ✅ After Prism Evolution, Fire base cards stop appearing
- ✅ Prism cards only appear after taking Prism Evolution

---

## Debug Logging

Check console for logs:
```
[NMC] Fire Mage applied to Player 0
[NMC] Applied burn to Player 1 for 3s
[NMC] Extended burn on Player 1 by 3s
[NMC] Prism Evolution applied - Player 0 now has orbiting prisms!
[NMC] Created 3 prisms for Player 0
[NMC] Prism hit! Spawning rainbow beams with X damage each
[NMC] Rainbow beam hit Player 1 for X damage
```

---

## Known Issues / TODO

### Implemented ✅
- [x] Burn debuff system (2% max HP/sec)
- [x] Fire base cards (4 cards)
- [x] Prism orbital system
- [x] Rainbow beam reflection
- [x] Prism class cards (4 cards)

### Not Yet Implemented ⏳
- [ ] Plasma Evolution (shotgun mode)
- [ ] Plasma class cards
- [ ] Water class (Freeze/Corrosion evolutions)
- [ ] Wind class (Space/Vibration evolutions)
- [ ] Earth class (Gravity/Plant evolutions)

---

## Quick Test Sequence

### Test 1: Basic Fire
1. Start game
2. Pick Fire Mage
3. Shoot enemy
4. ✅ Verify burn damage ticks

### Test 2: Prism System
1. Start game
2. Pick Fire Mage + Prism Evolution
3. Observe prisms orbiting
4. Shoot INTO your own prisms
5. ✅ Verify rainbow beams spawn
6. ✅ Verify beams hit enemy

### Test 3: Card Blocking
1. Take Fire Mage
2. Take Prism Evolution
3. Check next card draws
4. ✅ Fire base cards should not appear
5. ✅ Prism cards should now appear

---

## Troubleshooting

### MOD not loading
- Check: `BepInEx/LogOutput.log`
- Look for: `[NMC]` entries

### Prisms not appearing
- Ensure you took **Prism Evolution** card
- Check console for: "Created X prisms for Player Y"

### Bullets not triggering prisms
- Prisms only react to YOUR bullets
- Make sure bullets are hitting the prism colliders
- Try standing closer to prisms

### Build errors
```bash
# Clean rebuild
cd C:\Users\fumiy\prj\ROUNDS_MOD\NiriMagicClasses
dotnet clean
dotnet build
```

---

## Card Spawn Rate

Class cards have **2x spawn multiplier** (appear more frequently than vanilla cards)

---

## File Locations

```
Project:  C:\Users\fumiy\prj\ROUNDS_MOD\NiriMagicClasses\
Build:    bin\Debug\netstandard2.1\NiriMagicClasses.dll
Deploy:   C:\Users\fumiy\AppData\Roaming\r2modmanPlus-local\ROUNDS\profiles\Default\BepInEx\plugins\NiriMagicClasses\
```
