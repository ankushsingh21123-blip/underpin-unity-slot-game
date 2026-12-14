using System.Collections.Generic;

namespace UnderpinSlot
{
    /// <summary>Result of evaluating one spin.</summary>
    public sealed class SpinResult
    {
        public IReadOnlyList<SlotSymbol> Symbols { get; }
        public bool IsWin { get; }
        public SlotSymbol? WinningSymbol { get; }
        public int Payout { get; } // Credits returned to the player (0 on a loss).

        public SpinResult(IReadOnlyList<SlotSymbol> symbols, bool isWin,
                          SlotSymbol? winningSymbol, int payout)
        {
            Symbols = symbols;
            IsWin = isWin;
            WinningSymbol = winningSymbol;
            Payout = payout;
        }
    }

    /// <summary>
    /// Pure win/payout logic, deliberately free of Unity types so it can be
    /// unit-tested outside the Editor.
    /// Win rule (per assignment): all three slots show the same symbol.
    /// Bonus rule: Wild substitutes for any symbol, so Cherry-Cherry-Wild
    /// pays as three Cherries; three Wilds pay the top prize.
    /// </summary>
    public static class PayoutCalculator
    {
        public static SpinResult Evaluate(IReadOnlyList<SlotSymbol> symbols, int bet)
        {
            if (symbols == null || symbols.Count != 3)
                throw new System.ArgumentException("A spin must have exactly 3 symbols.", nameof(symbols));
            if (bet <= 0)
                throw new System.ArgumentOutOfRangeException(nameof(bet), "Bet must be positive.");

            // Collect the non-Wild symbols; Wilds match whatever remains.
            SlotSymbol? target = null;
            foreach (var symbol in symbols)
            {
                if (symbol == SlotSymbol.Wild) continue;
                if (target == null) target = symbol;
                else if (target.Value != symbol)
                    return new SpinResult(symbols, false, null, 0); // Two different symbols: loss.
            }

            // All Wilds -> top prize. Otherwise the single target symbol wins.
            SlotSymbol winning = target ?? SlotSymbol.Wild;
            int payout = bet * SymbolTable.Get(winning).PayoutMultiplier;
            return new SpinResult(symbols, true, winning, payout);
        }
    }
}
