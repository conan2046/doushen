using System;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.Migration
{
    [Serializable]
    public sealed class HeroViewEntry
    {
        public SinglePlayerHeroData hero;
        public int modelPic;
        public string feature;
        public string skillName;
        public string dialogue;
    }

    public sealed class HeroRosterController : MonoBehaviour
    {
        [SerializeField] private HeroCharacterScreen screen;
        [SerializeField] private Button previousButton;
        [SerializeField] private Button nextButton;
        [SerializeField] private CocosAniPlayer heroAnimation;
        [SerializeField] private HeroViewEntry[] entries = Array.Empty<HeroViewEntry>();
        [SerializeField] private int currentIndex;

        public int EntryCount => entries != null ? entries.Length : 0;
        public int CurrentIndex => currentIndex;
        public int CurrentHeroId => EntryCount > 0 && entries[currentIndex].hero != null ? entries[currentIndex].hero.id : 0;

        public void Initialize(
            HeroCharacterScreen valueScreen,
            Button previous,
            Button next,
            CocosAniPlayer animation,
            HeroViewEntry[] heroEntries,
            int initialIndex = 0)
        {
            screen = valueScreen;
            previousButton = previous;
            nextButton = next;
            heroAnimation = animation;
            entries = heroEntries ?? Array.Empty<HeroViewEntry>();
            currentIndex = EntryCount == 0 ? 0 : Mathf.Clamp(initialIndex, 0, EntryCount - 1);
            WireButtons();
            ShowCurrent();
        }

        public void ShowPrevious()
        {
            if (EntryCount == 0)
                return;
            currentIndex = (currentIndex - 1 + EntryCount) % EntryCount;
            ShowCurrent();
        }

        public void ShowNext()
        {
            if (EntryCount == 0)
                return;
            currentIndex = (currentIndex + 1) % EntryCount;
            ShowCurrent();
        }

        public void RewireButtons()
        {
            WireButtons();
        }

        private void Awake()
        {
            WireButtons();
            ShowCurrent();
        }

        private void WireButtons()
        {
            if (previousButton != null)
            {
                previousButton.onClick.RemoveAllListeners();
                previousButton.onClick.AddListener(ShowPrevious);
            }
            if (nextButton != null)
            {
                nextButton.onClick.RemoveAllListeners();
                nextButton.onClick.AddListener(ShowNext);
            }
        }

        private void ShowCurrent()
        {
            if (screen == null || heroAnimation == null || EntryCount == 0)
                return;

            HeroViewEntry entry = entries[currentIndex];
            if (entry == null || entry.hero == null)
                return;

            screen.SetHero(entry.hero);
            screen.SetHeroStaticDetails(entry.feature, entry.skillName, entry.feature, entry.dialogue);
            heroAnimation.Configure("Monster/btm" + entry.modelPic + "_zd");
        }
    }
}
