/*
 * Pure slot logic, mirrored 1:1 from the Unity C# classes
 * (SymbolTable / WeightedRandom / PayoutCalculator / Wallet).
 * No DOM access here, so it is unit-testable in Node (see ../tests).
 */
(function (global) {
  'use strict';

  // Single source of truth: weight = frequency out of 100,
  // payout = multiplier of total bet for three of a kind.
  var SYMBOLS = [
    { id: 'cherry',  name: 'Cherry',  glyph: '🍒', weight: 30, payout: 5 },
    { id: 'lemon',   name: 'Lemon',   glyph: '🍋', weight: 25, payout: 8 },
    { id: 'bell',    name: 'Bell',    glyph: '🔔', weight: 20, payout: 12 },
    { id: 'star',    name: 'Star',    glyph: '⭐', weight: 12, payout: 20 },
    { id: 'diamond', name: 'Diamond', glyph: '💎', weight: 7,  payout: 50 },
    { id: 'seven',   name: 'Seven',   glyph: '7️⃣', weight: 4,  payout: 100 },
    // Bonus symbol: substitutes for any symbol.
    { id: 'wild',    name: 'Wild',    glyph: '🃏', weight: 2,  payout: 150 }
  ];

  var TOTAL_WEIGHT = SYMBOLS.reduce(function (sum, s) { return sum + s.weight; }, 0);

  function symbolById(id) {
    for (var i = 0; i < SYMBOLS.length; i++) if (SYMBOLS[i].id === id) return SYMBOLS[i];
    throw new Error('Unknown symbol: ' + id);
  }

  // Deterministic RNG for tests (mulberry32); production uses Math.random.
  function seededRandom(seed) {
    var a = seed >>> 0;
    return function () {
      a |= 0; a = (a + 0x6D2B79F5) | 0;
      var t = Math.imul(a ^ (a >>> 15), 1 | a);
      t = (t + Math.imul(t ^ (t >>> 7), 61 | t)) ^ t;
      return ((t ^ (t >>> 14)) >>> 0) / 4294967296;
    };
  }

  // Weighted draw: probability proportional to symbol weight.
  function nextSymbol(random) {
    var roll = Math.floor((random || Math.random)() * TOTAL_WEIGHT);
    for (var i = 0; i < SYMBOLS.length; i++) {
      if (roll < SYMBOLS[i].weight) return SYMBOLS[i].id;
      roll -= SYMBOLS[i].weight;
    }
    return 'cherry'; // Unreachable.
  }

  /*
   * Win rule (per assignment): all three slots show the same symbol.
   * Bonus rule: Wild substitutes for any symbol; three Wilds = top prize.
   */
  function evaluate(symbols, bet) {
    if (!Array.isArray(symbols) || symbols.length !== 3)
      throw new Error('A spin must have exactly 3 symbols.');
    if (!Number.isSafeInteger(bet) || bet <= 0) throw new Error('Bet must be a positive integer.');

    var target = null;
    for (var i = 0; i < symbols.length; i++) {
      var s = symbols[i];
      symbolById(s); // Validate.
      if (s === 'wild') continue;
      if (target === null) target = s;
      else if (target !== s) return { isWin: false, winningSymbol: null, payout: 0 };
    }
    var winning = target || 'wild';
    return { isWin: true, winningSymbol: winning, payout: bet * symbolById(winning).payout };
  }

  function createWallet(startingBalance) {
    if (!Number.isSafeInteger(startingBalance) || startingBalance < 0) throw new Error('Starting balance must be a nonnegative integer.');
    var balance = startingBalance;
    return {
      get balance() { return balance; },
      canAfford: function (bet) { return Number.isSafeInteger(bet) && bet > 0 && balance >= bet; },
      tryPlaceBet: function (bet) {
        if (!this.canAfford(bet)) return false;
        balance -= bet; return true;
      },
      credit: function (amount) {
        if (!Number.isSafeInteger(amount) || amount < 0 || !Number.isSafeInteger(balance + amount)) {
          throw new Error('Invalid credit or balance overflow.');
        }
        balance += amount;
      }
    };
  }

  var api = {
    SYMBOLS: SYMBOLS, TOTAL_WEIGHT: TOTAL_WEIGHT, symbolById: symbolById,
    seededRandom: seededRandom, nextSymbol: nextSymbol,
    evaluate: evaluate, createWallet: createWallet
  };
  if (typeof module !== 'undefined' && module.exports) module.exports = api;
  global.SlotLogic = api;
})(typeof window !== 'undefined' ? window : globalThis);
