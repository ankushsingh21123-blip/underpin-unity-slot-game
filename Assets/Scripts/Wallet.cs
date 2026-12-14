namespace UnderpinSlot
{
    /// <summary>
    /// Player credit balance. Guards every mutation so the balance can
    /// never go negative and a spin can never start without funds.
    /// </summary>
    public sealed class Wallet
    {
        public int Balance { get; private set; }

        public Wallet(int startingBalance)
        {
            if (startingBalance < 0)
                throw new System.ArgumentOutOfRangeException(nameof(startingBalance));
            Balance = startingBalance;
        }

        public bool CanAfford(int bet) => bet > 0 && Balance >= bet;

        /// <summary>Deducts the bet. Returns false (no change) if unaffordable.</summary>
        public bool TryPlaceBet(int bet)
        {
            if (!CanAfford(bet)) return false;
            Balance -= bet;
            return true;
        }

        public void Credit(int amount)
        {
            if (amount < 0) throw new System.ArgumentOutOfRangeException(nameof(amount));
            Balance += amount;
        }
    }
}
