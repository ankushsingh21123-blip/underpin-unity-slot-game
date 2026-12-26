# Slot Machine — Unity Developer Intern Assignment

**Ankush Singh** · Underpin Services (Underpin Technology) · Deadline 16 Dec 2026, 10:00 AM IST

A 3-reel slot machine built to the assignment spec: win when all slots
show the same symbol, smooth ease-out reel animation, weighted RNG,
clear payout table, and a bonus Wild symbol.

## ▶ Play instantly (no Unity needed)

[Play the browser demo](https://ankushsingh21123-blip.github.io/underpin-unity-slot-game/).
It uses practice credits with no cash value. Your device's reduced-motion setting skips reel animation.
After editing the browser files, rebuild the Pages copy with <code>node scripts/build-preview.js</code>.

Open `web/index.html` in any browser. The web build mirrors the Unity
C# logic 1:1 — same symbol weights, payouts and Wild rule — so the
gameplay can be reviewed exactly as designed.

**Controls:** SPIN button · Bet −/+ (10/25/50/100 credits) · Reset.
Starting balance: 1000 credits.

## Payout table (three of a kind)

| Symbol | Weight | Pays |
|---|---|---|
| 🍒 Cherry | 30% | 5× bet |
| 🍋 Lemon | 25% | 8× bet |
| 🔔 Bell | 20% | 12× bet |
| ⭐ Star | 12% | 20× bet |
| 💎 Diamond | 7% | 50× bet |
| 7️⃣ Seven | 4% | 100× bet |
| 🃏 Wild (bonus) | 2% | 150× bet |

**Bonus feature:** Wild substitutes for any symbol — Cherry-Cherry-Wild
pays as three Cherries; three Wilds pay the 150× top prize.

## Spec checklist

- ✅ **Winning logic** — all three slots same symbol (`PayoutCalculator`)
- ✅ **Smooth reel animations** — ease-out symbol cycle, reels stop
  left-to-right, settle bounce (`ReelController.SpinTo`)
- ✅ **Clean symbol display** — one symbol + label per reel, consistent alignment
- ✅ **Randomized outcomes** — weighted RNG, seedable for tests (`WeightedRandom`)
- ✅ **Winning combinations & payouts** — table above, single source of
  truth in `SymbolTable`
- ✅ **Bonus feature** — Wild substitution symbol
- ✅ **OOP / clean code** — pure logic classes separated from Unity
  MonoBehaviours; meaningful names; commented throughout

## Architecture

```
Assets/Scripts/
  SlotSymbol.cs            enum of symbols
  SymbolDefinition.cs      SymbolTable: weights + payouts (data, one place)
  WeightedRandom.cs        weighted RNG (injectable seed)
  PayoutCalculator.cs      pure win/payout evaluation -> SpinResult
  Wallet.cs                balance with overdraft guards
  ReelController.cs        MonoBehaviour: reel spin animation
  SlotMachineController.cs MonoBehaviour: spin orchestration + UI
web/
  slot-logic.js            same pure logic in JS (no DOM)
  index.html               playable web build
tests/
  slot-logic.test.js       13 unit/simulation tests
```

Design notes:

- **Outcome before animation.** The RNG decides the result first; the
  reel animation only reveals it — how real slot machines work, and it
  keeps animation bugs from ever affecting fairness.
- **Logic has no Unity dependency.** `PayoutCalculator`, `Wallet` and
  `WeightedRandom` are plain C#, so they are unit-testable outside the
  Editor. The JS mirror is tested the same way (below).
- **Balancing is data-only.** Change a weight or payout in
  `SymbolTable` and the game, payout table and tests follow.

## Open in Unity

1. Unity Hub → Add project from this folder (2022.3 LTS or newer).
2. Follow `Assets/Scenes/SCENE-SETUP.md` (2-minute UI wiring; assign
   the provided asset sprites in enum order).
3. Press Play.

> Note: the assignment's asset pack is hosted on Google Drive and could
> not be downloaded from the build environment, so the web build uses
> clean built-in symbol glyphs. In Unity, the provided sprites slot
> into `ReelController.symbolSprites` with no code change.

## Tests

```bash
node tests/slot-logic.test.js
```

13 tests: every payout tier, Wild substitution, two-of-a-kind is not a
win, wallet overdraft guard, seeded-RNG reproducibility, distribution
vs weights over 100k draws, and a 200k-spin RTP simulation
(55.9% RTP, 6.69% win rate in the seeded run).

## Possible extensions

Paylines beyond the centre row, free-spin bonus round on three Stars,
sound effects, persistent balance via PlayerPrefs, and a certified
server-side RNG if this were ever real-money.
