using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace UnderpinSlot
{
    /// <summary>
    /// Animates one reel: symbols cycle rapidly, then ease out and settle
    /// on the predetermined result. The outcome is decided by the RNG
    /// before the animation starts (as in real slot machines) - the
    /// animation only reveals it, it never changes it.
    /// </summary>
    public sealed class ReelController : MonoBehaviour
    {
        [Tooltip("Image that shows the current symbol on this reel.")]
        [SerializeField] private Image symbolImage;

        [Tooltip("Sprites in SlotSymbol enum order: Cherry, Lemon, Bell, Star, Diamond, Seven, Wild.")]
        [SerializeField] private Sprite[] symbolSprites;

        private readonly WeightedRandom _shuffleRng = new WeightedRandom();

        public void ShowSymbol(SlotSymbol symbol)
        {
            symbolImage.sprite = symbolSprites[(int)symbol];
        }

        /// <summary>
        /// Spins for <paramref name="duration"/> seconds with an ease-out
        /// symbol cycle, landing exactly on <paramref name="result"/>.
        /// </summary>
        public IEnumerator SpinTo(SlotSymbol result, float duration)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                // Ease-out: the swap interval grows as the reel slows down.
                float progress = elapsed / duration;
                float interval = Mathf.Lerp(0.04f, 0.22f, progress * progress);
                ShowSymbol(_shuffleRng.NextSymbol());
                yield return new WaitForSeconds(interval);
                elapsed += interval;
            }

            ShowSymbol(result);

            // Small settle "bounce" so the stop feels physical.
            Vector3 baseScale = transform.localScale;
            transform.localScale = baseScale * 1.08f;
            yield return new WaitForSeconds(0.08f);
            transform.localScale = baseScale;
        }
    }
}
