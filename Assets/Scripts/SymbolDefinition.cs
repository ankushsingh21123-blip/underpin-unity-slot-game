using System.Collections.Generic;

namespace UnderpinSlot
{
    /// <summary>
    /// Immutable description of one symbol: how often it appears (weight)
    /// and what three-of-a-kind pays (multiplier of the total bet).
    /// Keeping this data in one table makes balancing a one-line change.
    /// </summary>
    public sealed class SymbolDefinition
    {
        public SlotSymbol Symbol { get; }
        public string DisplayName { get; }
        public int Weight { get; }          // Relative frequency out of 100.
        public int PayoutMultiplier { get; } // Paid for three of a kind.

        public SymbolDefinition(SlotSymbol symbol, string displayName, int weight, int payoutMultiplier)
        {
            Symbol = symbol;
            DisplayName = displayName;
            Weight = weight;
            PayoutMultiplier = payoutMultiplier;
        }
    }

    /// <summary>Single source of truth for symbol weights and payouts.</summary>
    public static class SymbolTable
    {
        public static readonly IReadOnlyList<SymbolDefinition> All = new List<SymbolDefinition>
        {
            new SymbolDefinition(SlotSymbol.Cherry,  "Cherry",  30,   5),
            new SymbolDefinition(SlotSymbol.Lemon,   "Lemon",   25,   8),
            new SymbolDefinition(SlotSymbol.Bell,    "Bell",    20,  12),
            new SymbolDefinition(SlotSymbol.Star,    "Star",    12,  20),
            new SymbolDefinition(SlotSymbol.Diamond, "Diamond",  7,  50),
            new SymbolDefinition(SlotSymbol.Seven,   "Seven",    4, 100),
            // Bonus symbol: substitutes for any symbol (see PayoutCalculator).
            new SymbolDefinition(SlotSymbol.Wild,    "Wild",     2, 150),
        };

        public static SymbolDefinition Get(SlotSymbol symbol)
        {
            foreach (var definition in All)
                if (definition.Symbol == symbol) return definition;
            throw new System.ArgumentOutOfRangeException(nameof(symbol));
        }
    }
}
