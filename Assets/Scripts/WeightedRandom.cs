using System;

namespace UnderpinSlot
{
    /// <summary>
    /// Weighted RNG for reel outcomes. Uses System.Random with an injectable
    /// seed so spins are unpredictable in play but reproducible in tests.
    /// Note: for a real-money product this would be replaced by a certified
    /// RNG on a server; the interface (NextSymbol) would not change.
    /// </summary>
    public sealed class WeightedRandom
    {
        private readonly Random _random;
        private readonly int _totalWeight;

        public WeightedRandom(int? seed = null)
        {
            _random = seed.HasValue ? new Random(seed.Value) : new Random();
            foreach (var definition in SymbolTable.All)
                _totalWeight += definition.Weight;
        }

        /// <summary>Draws one symbol, probability proportional to its weight.</summary>
        public SlotSymbol NextSymbol()
        {
            int roll = _random.Next(_totalWeight); // [0, totalWeight)
            foreach (var definition in SymbolTable.All)
            {
                if (roll < definition.Weight) return definition.Symbol;
                roll -= definition.Weight;
            }
            return SlotSymbol.Cherry; // Unreachable; satisfies the compiler.
        }
    }
}
