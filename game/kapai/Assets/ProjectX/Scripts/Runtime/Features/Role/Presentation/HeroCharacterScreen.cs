using System;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.Migration
{
    public sealed class HeroCharacterScreen : CocosUiScreen
    {
        public const string TitlePath = "Layer/Panel_12/Title/TitleName";
        public const string CloseButtonPath = "Layer/Panel_12/Title/CloseBtn";
        public const string AttributeTabPath = "Layer/Panel_12/Btn_ListView/Panel_10/Button1";
        public const string AttributeTabRedDotPath = "Layer/Panel_12/Btn_ListView/Panel_10/Button1/Prompt";
        public const string RenameButtonPath = "Layer/Node_3/btn_gaiming";
        public const string PreviousHeroButtonPath = "Layer/Node_3/Button_l";
        public const string NextHeroButtonPath = "Layer/Node_3/Button_r";
        public const string PowerValuePath = "Layer/Node_3/bg_zhanli/Value";
        public const string HeroSummaryPath = "Layer/Node_3/Tips_2";
        public const string AttackValuePath = "Layer/shenjiangInfoUI/Info/ScrollView_1/jichu/Attribute_1/Value";
        public const string HealthValuePath = "Layer/shenjiangInfoUI/Info/ScrollView_1/jichu/Attribute_2/Value";
        public const string PhysicalDefenseValuePath = "Layer/shenjiangInfoUI/Info/ScrollView_1/jichu/Attribute_3/Value";
        public const string MagicalDefenseValuePath = "Layer/shenjiangInfoUI/Info/ScrollView_1/jichu/Attribute_4/Value";
        public const string RoleValuePath = "Layer/shenjiangInfoUI/Info/ScrollView_1/Info/dingwei/Value";
        public const string SkillNamePath = "Layer/shenjiangInfoUI/Info/ScrollView_1/Skill/Item/SkillName";
        public const string SkillDescriptionPath = "Layer/shenjiangInfoUI/Info/ScrollView_1/Skill/Item/SkillInfo";
        public const string StarSkillDescriptionPath = "Layer/shenjiangInfoUI/Info/ScrollView_1/shengxingtianfu/Item/SkillInfo";
        public const string StarTalentDescriptionPath = "Layer/shenjiangInfoUI/Info/ScrollView_1/shengxingtianfu/Item/TalentInfo";
        public const string AdvanceTalentDescriptionPath = "Layer/shenjiangInfoUI/Info/ScrollView_1/jinjietianfu/Item/TalentInfo";
        public const string HeroDescriptionPath = "Layer/shenjiangInfoUI/Info/ScrollView_1/miaoshu/Item/Content";

        [SerializeField] private TopCurrencyBar currencyBar;
        [SerializeField] private Text titleText;
        [SerializeField] private Button closeButton;
        [SerializeField] private Button attributeTabButton;
        [SerializeField] private GameObject attributeTabRedDot;
        [SerializeField] private Button renameButton;

        public TopCurrencyBar CurrencyBar => currencyBar;
        public Text TitleText => titleText;
        public Button CloseButton => closeButton;
        public Button AttributeTabButton => attributeTabButton;
        public GameObject AttributeTabRedDot => attributeTabRedDot;
        public Button RenameButton => renameButton;

        public event Action BackRequested;
        public event Action AttributeTabRequested;
        public event Action RenameRequested;

        public void InitializeHeroScreen(
            CocosUiBinding[] screenBindings,
            TopCurrencyBar topCurrencyBar,
            Text title,
            Button close,
            Button attributeTab,
            GameObject tabRedDot,
            Button rename)
        {
            InitializeBindings(screenBindings);
            currencyBar = topCurrencyBar;
            titleText = title;
            closeButton = close;
            attributeTabButton = attributeTab;
            attributeTabRedDot = tabRedDot;
            renameButton = rename;
            WireDefaultButtons();
        }

        public void SetTitle(string value)
        {
            if (titleText != null)
                titleText.text = value ?? string.Empty;
            else
                TrySetText(TitlePath, value);
        }

        public bool SetCurrency(string key, long amount)
        {
            return currencyBar != null && currencyBar.SetAmount(key, amount);
        }

        public void SetAttributeTabRedDot(bool visible)
        {
            if (attributeTabRedDot != null)
                attributeTabRedDot.SetActive(visible);
        }

        public bool SetHero(SinglePlayerHeroData hero)
        {
            if (hero == null || hero.attr == null)
                return false;

            bool updated = true;
            updated &= TrySetText(PowerValuePath, hero.zhanDouli.ToString());
            updated &= TrySetText(HeroSummaryPath, hero.level + "级  " + hero.name + "  ★" + hero.star);
            updated &= TrySetText(AttackValuePath, hero.attr.attack.ToString());
            updated &= TrySetText(HealthValuePath, hero.attr.maxHp.ToString());
            updated &= TrySetText(PhysicalDefenseValuePath, hero.attr.wufang.ToString());
            updated &= TrySetText(MagicalDefenseValuePath, hero.attr.fafang.ToString());
            return updated;
        }

        public bool SetHeroStaticDetails(string role, string skillName, string skillDescription, string description)
        {
            bool updated = true;
            updated &= TrySetText(RoleValuePath, role);
            updated &= TrySetText(SkillNamePath, skillName);
            updated &= TrySetText(SkillDescriptionPath, skillDescription);
            updated &= TrySetText(StarSkillDescriptionPath, string.Empty);
            updated &= TrySetText(StarTalentDescriptionPath, string.Empty);
            updated &= TrySetText(AdvanceTalentDescriptionPath, string.Empty);
            updated &= TrySetText(HeroDescriptionPath, description);
            return updated;
        }

        private void Awake()
        {
            WireDefaultButtons();
        }

        private void WireDefaultButtons()
        {
            BindButton(closeButton, () =>
            {
                BackRequested?.Invoke();
                Close();
            });
            BindButton(attributeTabButton, () => AttributeTabRequested?.Invoke());
            BindButton(renameButton, () => RenameRequested?.Invoke());
        }

        private static void BindButton(Button button, Action callback)
        {
            if (button == null)
                return;

            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => callback());
        }
    }
}
