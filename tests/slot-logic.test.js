'use strict';
/* Run: node tests/slot-logic.test.js  (exit 0 = all pass) */
const assert = require('assert');
const L = require('../web/slot-logic.js');

let passed = 0;
function test(name, fn) { fn(); passed++; console.log('ok -', name); }

test('malformed credits cannot corrupt the balance', () => {
  const w = L.createWallet(1000);
  for (const bad of ['10', -1, 0.1, NaN, Infinity, null]) {
    assert.throws(() => L.createWallet(bad));
    assert.throws(() => w.credit(bad));
    assert.strictEqual(w.tryPlaceBet(bad), false);
    assert.throws(() => L.evaluate(['bell', 'bell', 'bell'], bad));
  }
  assert.throws(() => w.credit(Number.MAX_SAFE_INTEGER));
  assert.strictEqual(w.balance, 1000);
});

// --- Payout table / win logic ---
test('three cherries pay 5x bet', () => {
  assert.deepStrictEqual(L.evaluate(['cherry', 'cherry', 'cherry'], 10),
    { isWin: true, winningSymbol: 'cherry', payout: 50 });
});
test('three sevens pay 100x bet', () => {
  assert.strictEqual(L.evaluate(['seven', 'seven', 'seven'], 25).payout, 2500);
});
test('mixed symbols lose', () => {
  assert.deepStrictEqual(L.evaluate(['cherry', 'lemon', 'cherry'], 10),
    { isWin: false, winningSymbol: null, payout: 0 });
});
test('two of a kind is not a win (assignment: all slots same)', () => {
  assert.strictEqual(L.evaluate(['bell', 'bell', 'star'], 10).isWin, false);
});
test('wild substitutes to complete a triple', () => {
  const r = L.evaluate(['diamond', 'wild', 'diamond'], 10);
  assert.strictEqual(r.isWin, true);
  assert.strictEqual(r.winningSymbol, 'diamond');
  assert.strictEqual(r.payout, 500);
});
test('three wilds pay top prize 150x', () => {
  assert.strictEqual(L.evaluate(['wild', 'wild', 'wild'], 10).payout, 1500);
});
test('wild does not rescue two different symbols', () => {
  assert.strictEqual(L.evaluate(['cherry', 'wild', 'lemon'], 10).isWin, false);
});
test('invalid input throws', () => {
  assert.throws(() => L.evaluate(['cherry', 'cherry'], 10));
  assert.throws(() => L.evaluate(['cherry', 'cherry', 'cherry'], 0));
  assert.throws(() => L.evaluate(['cherry', 'cherry', 'nope'], 10));
});

// --- Wallet ---
test('wallet deducts, credits, never goes negative', () => {
  const w = L.createWallet(100);
  assert.strictEqual(w.tryPlaceBet(30), true);
  assert.strictEqual(w.balance, 70);
  assert.strictEqual(w.tryPlaceBet(100), false);
  assert.strictEqual(w.balance, 70);
  w.credit(50);
  assert.strictEqual(w.balance, 120);
});

// --- RNG ---
test('weights sum to 100', () => assert.strictEqual(L.TOTAL_WEIGHT, 100));
test('seeded RNG is reproducible', () => {
  const a = L.seededRandom(42), b = L.seededRandom(42);
  for (let i = 0; i < 50; i++) assert.strictEqual(L.nextSymbol(a), L.nextSymbol(b));
});
test('distribution roughly matches weights (100k draws)', () => {
  const rand = L.seededRandom(7);
  const counts = {};
  for (let i = 0; i < 100000; i++) { const s = L.nextSymbol(rand); counts[s] = (counts[s] || 0) + 1; }
  for (const s of L.SYMBOLS) {
    const observed = counts[s.id] / 1000; // percent
    assert.ok(Math.abs(observed - s.weight) < 1.5,
      `${s.id}: observed ${observed.toFixed(2)}% vs weight ${s.weight}%`);
  }
});
test('simulated RTP is sane (<100%, >5%) over 200k spins at bet 10', () => {
  const rand = L.seededRandom(99);
  let wagered = 0, returned = 0, wins = 0;
  for (let i = 0; i < 200000; i++) {
    const symbols = [L.nextSymbol(rand), L.nextSymbol(rand), L.nextSymbol(rand)];
    const r = L.evaluate(symbols, 10);
    wagered += 10; returned += r.payout; if (r.isWin) wins++;
  }
  const rtp = returned / wagered;
  console.log(`   RTP ${(rtp * 100).toFixed(1)}%, win rate ${(wins / 2000).toFixed(2)}%`);
  assert.ok(rtp < 1 && rtp > 0.05);
});

console.log(`\n${passed} tests passed.`);
