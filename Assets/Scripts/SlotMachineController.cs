using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace UnderpinSlot
{
    /// <summary>
    /// Orchestrates one spin: validate bet -> deduct -> draw RNG outcome ->
    /// animate reels left-to-right -> evaluate -> credit payout -> update UI.
    /// All rules live in the pure-logic classes (Wallet, WeightedRandom,
    /// PayoutCalculator); this class only coordinates Unity objects.
    /// </summary>
    public sealed class SlotMachineController : MonoBehaviour
    {
        [Header("Reels (left to right)")]
        [SerializeField] private ReelController[] reels = new ReelController[3];

        [Header("UI")]
        [SerializeField] private Text balanceText;
        [SerializeField] private Text betText;
        [SerializeField] private Text messageText;
        [SerializeField] private Button spinButton;

        [Header("Economy")]
        [SerializeField] private int startingBalance = 1000;
        [SerializeField] private int[] betOptions = { 10, 25, 50, 100 };

        private Wallet _wallet;
        private WeightedRandom _rng;
        private int _betIndex;
        private bool _isSpinning;

        private int CurrentBet => betOptions[_betIndex];

        private void Awake()
        {
            _wallet = new Wallet(startingBalance);
            _rng = new WeightedRandom();
            spinButton.onClick.AddListener(OnSpinPressed);
            RefreshUi("Place your bet and spin. Three of a kind wins!");
        }

        /// <summary>Hooked to the Bet +/- buttons in the scene.</summary>
        public void ChangeBet(int direction)
        {
            if (_isSpinning) return;
            _betIndex = Mathf.Clamp(_betIndex + direction, 0, betOptions.Length - 1);
            RefreshUi(messageText.text);
        }

        private void OnSpinPressed()
        {
            if (_isSpinning) return;
            if (!_wallet.TryPlaceBet(CurrentBet))
            {
                RefreshUi("Not enough credits for that bet.");
                return;
            }
            StartCoroutine(SpinRoutine());
        }

        private IEnumerator SpinRoutine()
        {
            _isSpinning = true;
            spinButton.interactable = false;
            RefreshUi("Spinning...");

            // Outcome first, animation second.
            var symbols = new[] { _rng.NextSymbol(), _rng.NextSymbol(), _rng.NextSymbol() };

            // Reels stop one after another for suspense.
            for (int i = 0; i < reels.Length; i++)
                yield return reels[i].SpinTo(symbols[i], 0.9f + i * 0.45f);

            SpinResult result = PayoutCalculator.Evaluate(symbols, CurrentBet);
            if (result.IsWin)
            {
                _wallet.Credit(result.Payout);
                RefreshUi($"WIN! Three {SymbolTable.Get(result.WinningSymbol.Value).DisplayName} " +
                          $"pays {result.Payout} credits.");
            }
            else
            {
                RefreshUi("No match. Spin again!");
            }

            _isSpinning = false;
            spinButton.interactable = true;
        }

        private void RefreshUi(string message)
        {
            balanceText.text = $"Balance: {_wallet.Balance}";
            betText.text = $"Bet: {CurrentBet}";
            messageText.text = message;
        }
    }
}
