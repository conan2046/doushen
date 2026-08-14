using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using ProjectX.Migration;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace ProjectX.Migration.Editor
{
    public static class CocosUiFeatureSampleBuilder
    {
        public const string FeaturePrefabDir = "Assets/ProjectX/GeneratedPrefabs/FeatureSamples";
        public const string HeroCharacterScreenPath = FeaturePrefabDir + "/HeroCharacterScreen.prefab";

        private const string FirstClassFramePath = "Assets/ProjectX/GeneratedPrefabs/Common/FirstClassFrame.prefab";
        private const string TopCurrencyBarPath = "Assets/ProjectX/GeneratedPrefabs/Common/TopCurrencyBar.prefab";
        private const string HeroContentPath = "Assets/ProjectX/GeneratedPrefabs/CocosUi/csd_yingxiongxinxiLayer.prefab";
        private const string CommonPanelPath = "Layer/Panel_12";
        private const int ReferenceWidth = 1334;
        private const int ReferenceHeight = 750;
        private const string HeroModelAnchorPath = "Layer/Node_3/Node";
        private const string HeroAnimationObjectName = "HeroAnimation";

        private static string SinglePlayerSavePath =>
            Path.GetFullPath(Path.Combine(Application.dataPath, "../../../../steam_game/game/player_data.json"));

        private static string HeroConfigPath =>
            Path.GetFullPath(Path.Combine(Application.dataPath, "../../../../steam_game/game/res/JsonData/hero.json"));

        private static readonly CaptureSize[] CaptureSizes =
        {
            new CaptureSize(1334, 750),
            new CaptureSize(1920, 1080),
            new CaptureSize(2340, 1080)
        };

        private static string OutputDir =>
            Path.GetFullPath(Path.Combine(Application.dataPath, "../../../Generated/CocosUi/Acceptance/FeatureSamples"));

        [MenuItem("ProjectX/Cocos UI Importer V2/Build Hero Character Screen Sample")]
        public static void BuildHeroCharacterScreenSample()
        {
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

            GameObject framePrefab = LoadRequiredPrefab(FirstClassFramePath);
            GameObject currencyPrefab = LoadRequiredPrefab(TopCurrencyBarPath);
            GameObject heroContentPrefab = LoadRequiredPrefab(HeroContentPath);
            if (framePrefab == null || currencyPrefab == null || heroContentPrefab == null)
                return;

            Directory.CreateDirectory(FeaturePrefabDir);

            GameObject root = new GameObject("HeroCharacterScreen", typeof(RectTransform));
            RectTransform rootRect = root.GetComponent<RectTransform>();
            rootRect.anchorMin = Vector2.zero;
            rootRect.anchorMax = Vector2.zero;
            rootRect.pivot = Vector2.zero;
            rootRect.sizeDelta = new Vector2(ReferenceWidth, ReferenceHeight);

            GameObject frame = InstantiatePrefab(framePrefab, "FirstClassFrame", root.transform);
            GameObject content = InstantiatePrefab(heroContentPrefab, "yingxiongxinxiLayer", root.transform);
            GameObject currency = InstantiatePrefab(currencyPrefab, "TopCurrencyBar", root.transform);

            DestroyMetadataPath(content, CommonPanelPath);
            FixFeatureZeroSizeText(content, "Layer/Node_3/btn_gaiming/Text");
            RebuildBinding(content, "csd/yingxiongxinxiLayer.csb#Content");

            CocosUiBinding frameBinding = frame.GetComponent<CocosUiBinding>();
            CocosUiBinding contentBinding = content.GetComponent<CocosUiBinding>();
            CocosUiBinding currencyBinding = currency.GetComponent<CocosUiBinding>();

            TopCurrencyBar currencyBar = currency.GetComponent<TopCurrencyBar>();
            if (currencyBar == null)
                currencyBar = currency.AddComponent<TopCurrencyBar>();
            currencyBar.Initialize(currencyBinding, BuildCurrencySlots(currencyBinding));

            HeroCharacterScreen screen = root.AddComponent<HeroCharacterScreen>();
            screen.InitializeHeroScreen(
                new[] { frameBinding, contentBinding, currencyBinding },
                currencyBar,
                GetText(frameBinding, HeroCharacterScreen.TitlePath),
                GetButton(frameBinding, HeroCharacterScreen.CloseButtonPath),
                GetButton(frameBinding, HeroCharacterScreen.AttributeTabPath),
                Find(frameBinding, HeroCharacterScreen.AttributeTabRedDotPath),
                GetButton(contentBinding, HeroCharacterScreen.RenameButtonPath));

            SinglePlayerSaveData saveData = LoadRequiredSinglePlayerSave();
            SinglePlayerHeroData hero = saveData.GetFirstDeployedHero();
            if (hero == null)
                throw new InvalidOperationException("Single-player save contains no hero data: " + SinglePlayerSavePath);
            HeroViewEntry[] heroEntries = BuildHeroViewEntries(saveData.heroes);
            if (heroEntries.Length == 0)
                throw new InvalidOperationException("Single-player save contains no usable hero entries: " + SinglePlayerSavePath);
            CocosAniPlayer heroAnimation = AddHeroAnimation(content, heroEntries[0].modelPic);

            screen.SetTitle("\u795e\u5c06\u517b\u6210");
            ConfigureText(content, HeroCharacterScreen.RoleValuePath, 18, TextAnchor.MiddleLeft);
            ConfigureText(content, HeroCharacterScreen.SkillNamePath, 18, TextAnchor.MiddleLeft);
            ConfigureText(content, HeroCharacterScreen.SkillDescriptionPath, 18, TextAnchor.MiddleLeft);
            ConfigureText(content, HeroCharacterScreen.HeroDescriptionPath, 18, TextAnchor.MiddleCenter);
            HeroRosterController rosterController = root.AddComponent<HeroRosterController>();
            rosterController.Initialize(
                screen,
                GetButton(contentBinding, HeroCharacterScreen.PreviousHeroButtonPath),
                GetButton(contentBinding, HeroCharacterScreen.NextHeroButtonPath),
                heroAnimation,
                heroEntries);
            screen.SetAttributeTabRedDot(false);
            screen.SetCurrency("GoldIcon1", saveData.money);
            screen.SetCurrency("GoldIcon3", saveData.tongBao);
            screen.SetCurrency("GoldIcon4", saveData.bindTongBao);

            PrefabUtility.SaveAsPrefabAsset(root, HeroCharacterScreenPath);
            Object.DestroyImmediate(root);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            FeatureAcceptanceReport report = RunHeroCharacterScreenAcceptance();
            string summary = "Cocos UI Feature Sample: built " + HeroCharacterScreenPath +
                             ", errors=" + report.errors +
                             ", warnings=" + report.warnings +
                             ", screenshots=" + report.screenshots.Count +
                             ". Report: " + report.reportPath;
            if (report.errors > 0)
                Debug.LogError(summary);
            else if (report.warnings > 0)
                Debug.LogWarning(summary);
            else
                Debug.Log(summary);
        }

        [MenuItem("ProjectX/Cocos UI Importer V2/Run Hero Character Screen Acceptance")]
        public static FeatureAcceptanceReport RunHeroCharacterScreenAcceptance()
        {
            Directory.CreateDirectory(OutputDir);
            string screenshotDir = Path.Combine(OutputDir, "Screenshots");
            Directory.CreateDirectory(screenshotDir);

            FeatureAcceptanceReport report = new FeatureAcceptanceReport
            {
                generatedAt = DateTime.Now.ToString("s"),
                prefabPath = HeroCharacterScreenPath,
                dataSourcePath = NormalizePath(SinglePlayerSavePath)
            };

            SinglePlayerSaveData saveData = TryLoadSinglePlayerSave(report);
            SinglePlayerHeroData expectedHero = saveData != null ? saveData.GetFirstDeployedHero() : null;
            HeroStaticDefinition expectedDefinition = null;
            if (expectedHero != null)
            {
                report.heroId = expectedHero.id;
                report.heroName = expectedHero.name;
                report.heroCount = saveData.heroes != null ? saveData.heroes.Length : 0;
                try
                {
                    expectedDefinition = LoadRequiredHeroDefinition(expectedHero.id);
                    report.heroPic = expectedDefinition.pic;
                }
                catch (Exception exception)
                {
                    AddIssue(report, "error", "HERO_CONFIG_LOAD_FAILED", string.Empty, exception.Message);
                }
            }
            else if (saveData != null)
            {
                AddIssue(report, "error", "HERO_DATA_MISSING", string.Empty, "Single-player save contains no hero data.");
            }

            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(HeroCharacterScreenPath);
            GameObject referencePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(HeroContentPath);
            ValidateHeroPrefab(prefab, expectedHero, expectedDefinition, report);

            if (prefab != null)
            {
                foreach (CaptureSize size in CaptureSizes)
                {
                    Texture2D sample = CapturePrefab(prefab, screenshotDir, "HeroCharacterScreen", size, report);
                    if (sample == null)
                        continue;

                    report.screenshots.Add(NormalizePath(Path.Combine(screenshotDir, "HeroCharacterScreen__" + size.width + "x" + size.height + ".png")));
                    if (referencePrefab != null)
                    {
                        Texture2D reference = CapturePrefab(referencePrefab, screenshotDir, "csd_yingxiongxinxiLayer_reference", size, report);
                        if (reference != null)
                        {
                            string comparePath = Path.Combine(screenshotDir, "HeroCharacterScreen_compare__" + size.width + "x" + size.height + ".png");
                            WriteSideBySide(reference, sample, comparePath);
                            report.comparisons.Add(NormalizePath(comparePath));
                            Object.DestroyImmediate(reference);
                        }
                    }
                    Object.DestroyImmediate(sample);
                }

                int heroStates = Mathf.Min(report.heroCount, 3);
                for (int heroIndex = 1; heroIndex < heroStates; heroIndex++)
                {
                    string stateName = "HeroCharacterScreen_Hero" + (heroIndex + 1);
                    Texture2D state = CapturePrefab(prefab, screenshotDir, stateName, CaptureSizes[0], report, heroIndex);
                    if (state == null)
                        continue;
                    report.screenshots.Add(NormalizePath(Path.Combine(
                        screenshotDir,
                        stateName + "__" + CaptureSizes[0].width + "x" + CaptureSizes[0].height + ".png")));
                    report.heroStateScreenshots++;
                    Object.DestroyImmediate(state);
                }

                Texture2D animationFrame = CapturePrefab(
                    prefab,
                    screenshotDir,
                    "HeroCharacterScreen_AnimationFrame2",
                    CaptureSizes[0],
                    report,
                    0,
                    1);
                if (animationFrame != null)
                {
                    report.screenshots.Add(NormalizePath(Path.Combine(
                        screenshotDir,
                        "HeroCharacterScreen_AnimationFrame2__" + CaptureSizes[0].width + "x" + CaptureSizes[0].height + ".png")));
                    Object.DestroyImmediate(animationFrame);
                }
            }

            report.errors = CountIssues(report.issues, "error");
            report.warnings = CountIssues(report.issues, "warning");
            report.reportPath = NormalizePath(Path.Combine(OutputDir, "hero_character_screen_acceptance_report.json"));
            File.WriteAllText(report.reportPath, JsonUtility.ToJson(report, true));
            AssetDatabase.Refresh();
            return report;
        }

        private static GameObject LoadRequiredPrefab(string path)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null)
                Debug.LogError("Cocos UI Feature Sample: missing prefab: " + path);
            return prefab;
        }

        private static SinglePlayerSaveData LoadRequiredSinglePlayerSave()
        {
            if (!File.Exists(SinglePlayerSavePath))
                throw new FileNotFoundException("Single-player save was not found.", SinglePlayerSavePath);
            return SinglePlayerSaveData.Parse(File.ReadAllText(SinglePlayerSavePath));
        }

        private static SinglePlayerSaveData TryLoadSinglePlayerSave(FeatureAcceptanceReport report)
        {
            try
            {
                return LoadRequiredSinglePlayerSave();
            }
            catch (Exception exception)
            {
                AddIssue(report, "error", "SINGLE_PLAYER_DATA_LOAD_FAILED", string.Empty, exception.Message);
                return null;
            }
        }

        private static HeroStaticDefinition LoadRequiredHeroDefinition(int heroId)
        {
            if (!File.Exists(HeroConfigPath))
                throw new FileNotFoundException("Hero configuration was not found.", HeroConfigPath);

            JArray definitions = JArray.Parse(File.ReadAllText(HeroConfigPath));
            foreach (JObject definition in definitions.OfType<JObject>())
            {
                if ((int)definition["id"] != heroId)
                    continue;

                JArray skills = definition["skill"] as JArray;
                return new HeroStaticDefinition
                {
                    id = heroId,
                    pic = (int)definition["pic"],
                    feature = (string)definition["feature"] ?? string.Empty,
                    dialogue = (string)definition["dialogue"] ?? string.Empty,
                    skillId = skills != null && skills.Count > 0 ? (int)skills[0] : 0
                };
            }

            throw new InvalidOperationException("Hero configuration entry was not found for id " + heroId + ".");
        }

        private static HeroViewEntry[] BuildHeroViewEntries(SinglePlayerHeroData[] heroes)
        {
            if (heroes == null)
                return Array.Empty<HeroViewEntry>();

            return heroes
                .Where(hero => hero != null)
                .OrderBy(hero => hero.fightPos > 0 ? hero.fightPos : int.MaxValue)
                .ThenBy(hero => hero.id)
                .Select(hero =>
                {
                    HeroStaticDefinition definition = LoadRequiredHeroDefinition(hero.id);
                    return new HeroViewEntry
                    {
                        hero = hero,
                        modelPic = definition.pic,
                        feature = definition.feature,
                        skillName = definition.skillId > 0 ? "技能 " + definition.skillId : "技能",
                        dialogue = definition.dialogue
                    };
                })
                .ToArray();
        }

        private static CocosAniPlayer AddHeroAnimation(GameObject content, int modelPic)
        {
            CocosNodeMetadata anchor = FindMetadata(content, HeroModelAnchorPath);
            if (anchor == null)
                throw new InvalidOperationException("Hero model anchor is missing: " + HeroModelAnchorPath);

            GameObject animationObject = new GameObject(HeroAnimationObjectName, typeof(RectTransform), typeof(CocosAniPlayer));
            RectTransform rect = animationObject.GetComponent<RectTransform>();
            rect.SetParent(anchor.transform, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.zero;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(0f, 20f);
            rect.sizeDelta = Vector2.zero;
            rect.localScale = new Vector3(1.2f, 1.2f, 1f);
            CocosAniPlayer player = animationObject.GetComponent<CocosAniPlayer>();
            if (!player.ConfigureAndLoad("Monster/btm" + modelPic + "_zd"))
                throw new InvalidOperationException(
                    "Hero ANI could not be loaded: Monster/btm" + modelPic + "_zd. " + player.LoadError);
            return player;
        }

        private static void ConfigureText(GameObject root, string path, int fontSize, TextAnchor alignment)
        {
            CocosNodeMetadata metadata = FindMetadata(root, path);
            Text text = metadata != null ? metadata.GetComponent<Text>() : null;
            if (text == null)
                throw new InvalidOperationException("Text style target is missing: " + path);

            text.resizeTextForBestFit = false;
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Truncate;
        }

        private static GameObject InstantiatePrefab(GameObject prefab, string name, Transform parent)
        {
            GameObject go = PrefabUtility.InstantiatePrefab(prefab) as GameObject;
            if (go == null)
                go = Object.Instantiate(prefab);

            go.name = name;
            go.transform.SetParent(parent, false);
            return go;
        }

        private static void DestroyMetadataPath(GameObject root, string path)
        {
            CocosNodeMetadata metadata = FindMetadata(root, path);
            if (metadata != null)
                Object.DestroyImmediate(metadata.gameObject);
        }

        private static void FixFeatureZeroSizeText(GameObject root, string path)
        {
            CocosNodeMetadata metadata = FindMetadata(root, path);
            if (metadata == null)
                return;

            RectTransform rect = metadata.transform as RectTransform;
            if (rect != null && (rect.sizeDelta.x <= 0f || rect.sizeDelta.y <= 0f))
                rect.sizeDelta = new Vector2(60f, 22f);
        }

        private static CocosNodeMetadata FindMetadata(GameObject root, string path)
        {
            foreach (CocosNodeMetadata metadata in root.GetComponentsInChildren<CocosNodeMetadata>(true))
            {
                if (metadata.path == path)
                    return metadata;
            }
            return null;
        }

        private static void RebuildBinding(GameObject root, string source)
        {
            CocosUiBinding binding = root.GetComponent<CocosUiBinding>();
            if (binding == null)
                binding = root.AddComponent<CocosUiBinding>();

            List<CocosNodeReference> references = new List<CocosNodeReference>();
            foreach (CocosNodeMetadata metadata in root.GetComponentsInChildren<CocosNodeMetadata>(true))
            {
                references.Add(new CocosNodeReference
                {
                    path = metadata.path,
                    className = metadata.className,
                    tag = metadata.tag,
                    actionTag = metadata.actionTag,
                    target = metadata.gameObject
                });
            }
            binding.Initialize(source, references);
        }

        private static TopCurrencyBar.Slot[] BuildCurrencySlots(CocosUiBinding binding)
        {
            return new[]
            {
                BuildCurrencySlot(binding, "GoldIcon1"),
                BuildCurrencySlot(binding, "GoldIcon3"),
                BuildCurrencySlot(binding, "GoldIcon4")
            };
        }

        private static TopCurrencyBar.Slot BuildCurrencySlot(CocosUiBinding binding, string key)
        {
            string amountPath = "Layer/GoldCheck/" + key + "/GoldNumBg/Num";
            string addPath = "Layer/GoldCheck/" + key + "/AddBtn";
            return new TopCurrencyBar.Slot
            {
                key = key,
                amountPath = amountPath,
                addButtonPath = addPath,
                amountText = GetText(binding, amountPath),
                addButton = GetButton(binding, addPath)
            };
        }

        private static GameObject Find(CocosUiBinding binding, string path)
        {
            return binding != null ? binding.Find(path) : null;
        }

        private static Text GetText(CocosUiBinding binding, string path)
        {
            GameObject go = Find(binding, path);
            return go != null ? go.GetComponent<Text>() : null;
        }

        private static Button GetButton(CocosUiBinding binding, string path)
        {
            GameObject go = Find(binding, path);
            return go != null ? go.GetComponent<Button>() : null;
        }

        private static void ValidateHeroPrefab(
            GameObject prefab,
            SinglePlayerHeroData expectedHero,
            HeroStaticDefinition expectedDefinition,
            FeatureAcceptanceReport report)
        {
            if (prefab == null)
            {
                AddIssue(report, "error", "PREFAB_MISSING", string.Empty, "Prefab not found: " + HeroCharacterScreenPath);
                return;
            }

            GameObject instance = PrefabUtility.InstantiatePrefab(prefab) as GameObject;
            if (instance == null)
                instance = Object.Instantiate(prefab);

            try
            {
                HeroCharacterScreen screen = instance.GetComponent<HeroCharacterScreen>();
                if (screen == null)
                {
                    AddIssue(report, "error", "SCREEN_COMPONENT_MISSING", string.Empty, "HeroCharacterScreen component is missing.");
                    return;
                }

                Require(screen.TitleText, report, "TITLE_BINDING_MISSING", HeroCharacterScreen.TitlePath);
                Require(screen.CloseButton, report, "CLOSE_BINDING_MISSING", HeroCharacterScreen.CloseButtonPath);
                Require(screen.AttributeTabButton, report, "TAB_BINDING_MISSING", HeroCharacterScreen.AttributeTabPath);
                Require(screen.AttributeTabRedDot, report, "TAB_REDDOT_BINDING_MISSING", HeroCharacterScreen.AttributeTabRedDotPath);
                Require(screen.RenameButton, report, "RENAME_BINDING_MISSING", HeroCharacterScreen.RenameButtonPath);
                Button previousButton = GetButton(screen.Bindings[1], HeroCharacterScreen.PreviousHeroButtonPath);
                Button nextButton = GetButton(screen.Bindings[1], HeroCharacterScreen.NextHeroButtonPath);
                Require(previousButton, report, "PREVIOUS_HERO_BUTTON_MISSING", HeroCharacterScreen.PreviousHeroButtonPath);
                Require(nextButton, report, "NEXT_HERO_BUTTON_MISSING", HeroCharacterScreen.NextHeroButtonPath);

                HeroRosterController roster = instance.GetComponent<HeroRosterController>();
                if (roster == null)
                {
                    AddIssue(report, "error", "HERO_ROSTER_CONTROLLER_MISSING", string.Empty, "HeroRosterController component is missing.");
                }
                else
                {
                    roster.RewireButtons();
                    if (roster.EntryCount != report.heroCount)
                        AddIssue(report, "error", "HERO_ROSTER_COUNT_MISMATCH", string.Empty, "Expected " + report.heroCount + " heroes but found " + roster.EntryCount + ".");
                    int initialHeroId = roster.CurrentHeroId;
                    if (nextButton != null && roster.EntryCount > 1)
                    {
                        nextButton.onClick.Invoke();
                        report.interactionChecks++;
                        if (roster.CurrentHeroId == initialHeroId)
                            AddIssue(report, "error", "NEXT_HERO_INTERACTION_FAILED", HeroCharacterScreen.NextHeroButtonPath, "Next hero button did not change the selected hero.");
                    }
                    if (previousButton != null && roster.EntryCount > 1)
                    {
                        previousButton.onClick.Invoke();
                        report.interactionChecks++;
                        if (roster.CurrentHeroId != initialHeroId)
                            AddIssue(report, "error", "PREVIOUS_HERO_INTERACTION_FAILED", HeroCharacterScreen.PreviousHeroButtonPath, "Previous hero button did not restore the selected hero.");
                    }
                }

                if (expectedHero != null)
                {
                    RequireTextValue(screen, HeroCharacterScreen.PowerValuePath, expectedHero.zhanDouli.ToString(), report);
                    RequireTextValue(screen, HeroCharacterScreen.HeroSummaryPath, expectedHero.name, report, true);
                    RequireTextValue(screen, HeroCharacterScreen.AttackValuePath, expectedHero.attr.attack.ToString(), report);
                    RequireTextValue(screen, HeroCharacterScreen.HealthValuePath, expectedHero.attr.maxHp.ToString(), report);
                    RequireTextValue(screen, HeroCharacterScreen.PhysicalDefenseValuePath, expectedHero.attr.wufang.ToString(), report);
                    RequireTextValue(screen, HeroCharacterScreen.MagicalDefenseValuePath, expectedHero.attr.fafang.ToString(), report);
                }
                if (expectedDefinition != null)
                {
                    RequireTextValue(screen, HeroCharacterScreen.RoleValuePath, expectedDefinition.feature, report);
                    RequireTextValue(screen, HeroCharacterScreen.SkillDescriptionPath, expectedDefinition.feature, report);
                    RequireTextValue(screen, HeroCharacterScreen.HeroDescriptionPath, expectedDefinition.dialogue, report);
                    CocosAniPlayer player = instance.GetComponentInChildren<CocosAniPlayer>(true);
                    if (player == null || !player.LoadNow() || player.FrameCount < 2 || player.ActionCount < 1)
                        AddIssue(report, "error", "HERO_ANI_INVALID", HeroModelAnchorPath,
                            player == null ? "Hero ANI player is missing." : "Hero ANI failed validation: " + player.LoadError);
                    else
                    {
                        int initialFrame = player.CurrentActionFrame;
                        player.AdvanceOneFrame();
                        report.interactionChecks++;
                        if (player.CurrentActionFrame == initialFrame)
                            AddIssue(report, "error", "HERO_ANI_FRAME_ADVANCE_FAILED", HeroModelAnchorPath,
                                "Hero ANI did not advance to the next action frame.");
                    }
                }

                if (screen.CurrencyBar == null || screen.CurrencyBar.Slots.Length != 3)
                {
                    AddIssue(report, "error", "CURRENCY_BINDING_MISSING", string.Empty, "Top currency bar requires 3 slots.");
                }
                else
                {
                    foreach (TopCurrencyBar.Slot slot in screen.CurrencyBar.Slots)
                    {
                        Require(slot.amountText, report, "CURRENCY_AMOUNT_BINDING_MISSING", slot.amountPath);
                        Require(slot.addButton, report, "CURRENCY_ADD_BINDING_MISSING", slot.addButtonPath);
                    }
                }

                ValidateNoZeroSizedVisibleGraphics(instance, report);
                ValidateNoCompressedScale9(instance, report);
            }
            finally
            {
                Object.DestroyImmediate(instance);
            }
        }

        private static void Require(Object value, FeatureAcceptanceReport report, string code, string path)
        {
            if (value == null)
                AddIssue(report, "error", code, path, "Required UI binding is missing.");
        }

        private static void RequireTextValue(
            HeroCharacterScreen screen,
            string path,
            string expected,
            FeatureAcceptanceReport report,
            bool contains = false)
        {
            GameObject node = screen.Find(path);
            Text text = node != null ? node.GetComponent<Text>() : null;
            if (text == null)
            {
                AddIssue(report, "error", "HERO_TEXT_BINDING_MISSING", path, "Required hero text binding is missing.");
                return;
            }

            bool matches = contains ? text.text.Contains(expected) : text.text == expected;
            if (!matches)
                AddIssue(report, "error", "HERO_DATA_MISMATCH", path, "Expected '" + expected + "' but found '" + text.text + "'.");
        }

        private static void ValidateNoZeroSizedVisibleGraphics(GameObject root, FeatureAcceptanceReport report)
        {
            foreach (Graphic graphic in root.GetComponentsInChildren<Graphic>(true))
            {
                if (!graphic.gameObject.activeInHierarchy || graphic.color.a <= 0.01f)
                    continue;

                Rect rect = graphic.rectTransform.rect;
                if (rect.width <= 0f || rect.height <= 0f)
                    AddIssue(report, "warning", "VISIBLE_GRAPHIC_ZERO_SIZE", NodePath(graphic.gameObject), "Visible Graphic has a zero-sized RectTransform.");
            }
        }

        private static void ValidateNoCompressedScale9(GameObject root, FeatureAcceptanceReport report)
        {
            foreach (Image image in root.GetComponentsInChildren<Image>(true))
            {
                if (!image.gameObject.activeInHierarchy || image.type != Image.Type.Sliced || image.sprite == null)
                    continue;

                Rect rect = image.rectTransform.rect;
                Vector4 border = image.sprite.border;
                if (rect.width < border.x + border.z || rect.height < border.y + border.w)
                    AddIssue(report, "warning", "SCALE9_BORDER_COMPRESSED", NodePath(image.gameObject), "Target rect compresses sprite borders.");
            }
        }

        private static Texture2D CapturePrefab(
            GameObject prefab,
            string outputDir,
            string baseName,
            CaptureSize size,
            FeatureAcceptanceReport report,
            int heroIndex = 0,
            int animationFrames = 0)
        {
            GameObject cameraObject = null;
            GameObject canvasObject = null;
            GameObject wrapperObject = null;
            GameObject instance = null;
            RenderTexture renderTexture = null;
            RenderTexture previous = RenderTexture.active;

            try
            {
                cameraObject = new GameObject("FeatureSampleCamera", typeof(Camera));
                Camera camera = cameraObject.GetComponent<Camera>();
                camera.enabled = false;
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color(0f, 0f, 0f, 0f);
                camera.orthographic = true;
                camera.nearClipPlane = 0.1f;
                camera.farClipPlane = 1000f;

                renderTexture = new RenderTexture(size.width, size.height, 24, RenderTextureFormat.ARGB32);
                renderTexture.Create();
                camera.targetTexture = renderTexture;

                canvasObject = new GameObject("FeatureSampleCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
                Canvas canvas = canvasObject.GetComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = camera;
                canvas.planeDistance = 100f;
                canvas.referencePixelsPerUnit = 100f;
                CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
                scaler.scaleFactor = 1f;
                scaler.referencePixelsPerUnit = 100f;

                wrapperObject = new GameObject("ReferenceFrame", typeof(RectTransform));
                RectTransform wrapper = wrapperObject.GetComponent<RectTransform>();
                wrapper.SetParent(canvasObject.transform, false);
                wrapper.anchorMin = Vector2.zero;
                wrapper.anchorMax = Vector2.zero;
                wrapper.pivot = Vector2.zero;
                wrapper.sizeDelta = new Vector2(ReferenceWidth, ReferenceHeight);
                float fitScale = Mathf.Min(size.width / (float)ReferenceWidth, size.height / (float)ReferenceHeight);
                wrapper.localScale = new Vector3(fitScale, fitScale, 1f);
                wrapper.anchoredPosition = new Vector2(
                    (size.width - ReferenceWidth * fitScale) * 0.5f,
                    (size.height - ReferenceHeight * fitScale) * 0.5f);

                instance = Object.Instantiate(prefab);
                instance.name = prefab.name;
                instance.transform.SetParent(wrapper, false);
                CocosAniPlayer animation = instance.GetComponentInChildren<CocosAniPlayer>(true);
                if (animation != null)
                    animation.LoadNow();
                HeroRosterController roster = instance.GetComponent<HeroRosterController>();
                for (int i = 0; roster != null && i < heroIndex; i++)
                    roster.ShowNext();
                animation = instance.GetComponentInChildren<CocosAniPlayer>(true);
                for (int i = 0; animation != null && i < animationFrames; i++)
                    animation.AdvanceOneFrame();

                Canvas.ForceUpdateCanvases();
                camera.Render();
                RenderTexture.active = renderTexture;

                Texture2D texture = new Texture2D(size.width, size.height, TextureFormat.RGBA32, false);
                texture.ReadPixels(new Rect(0, 0, size.width, size.height), 0, 0);
                texture.Apply(false, false);

                string outputPath = Path.Combine(outputDir, baseName + "__" + size.width + "x" + size.height + ".png");
                File.WriteAllBytes(outputPath, texture.EncodeToPNG());
                if (IsBlank(texture))
                    AddIssue(report, "error", "RENDER_BLANK", string.Empty, baseName + " rendered blank at " + size.width + "x" + size.height + ".");

                return texture;
            }
            catch (Exception exception)
            {
                AddIssue(report, "error", "SCREENSHOT_FAILED", string.Empty, baseName + " " + size.width + "x" + size.height + ": " + exception.Message);
                return null;
            }
            finally
            {
                RenderTexture.active = previous;
                if (renderTexture != null)
                {
                    renderTexture.Release();
                    Object.DestroyImmediate(renderTexture);
                }
                if (instance != null)
                    Object.DestroyImmediate(instance);
                if (wrapperObject != null)
                    Object.DestroyImmediate(wrapperObject);
                if (canvasObject != null)
                    Object.DestroyImmediate(canvasObject);
                if (cameraObject != null)
                    Object.DestroyImmediate(cameraObject);
            }
        }

        private static void WriteSideBySide(Texture2D left, Texture2D right, string outputPath)
        {
            int width = left.width + right.width;
            int height = Mathf.Max(left.height, right.height);
            Texture2D combined = new Texture2D(width, height, TextureFormat.RGBA32, false);
            Color clear = new Color(0f, 0f, 0f, 0f);
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                    combined.SetPixel(x, y, clear);
            }

            combined.SetPixels(0, 0, left.width, left.height, left.GetPixels());
            combined.SetPixels(left.width, 0, right.width, right.height, right.GetPixels());
            combined.Apply(false, false);
            File.WriteAllBytes(outputPath, combined.EncodeToPNG());
            Object.DestroyImmediate(combined);
        }

        private static bool IsBlank(Texture2D texture)
        {
            int step = Mathf.Max(1, Mathf.Max(texture.width, texture.height) / 256);
            int visible = 0;
            for (int y = 0; y < texture.height; y += step)
            {
                for (int x = 0; x < texture.width; x += step)
                {
                    if (texture.GetPixel(x, y).a > 0.02f && ++visible >= 16)
                        return false;
                }
            }
            return true;
        }

        private static string NodePath(GameObject go)
        {
            CocosNodeMetadata metadata = go.GetComponent<CocosNodeMetadata>();
            return metadata != null ? metadata.path : string.Empty;
        }

        private static void AddIssue(FeatureAcceptanceReport report, string severity, string code, string nodePath, string message)
        {
            report.issues.Add(new FeatureIssue
            {
                severity = severity,
                code = code,
                nodePath = nodePath ?? string.Empty,
                message = message
            });
        }

        private static int CountIssues(List<FeatureIssue> issues, string severity)
        {
            int count = 0;
            foreach (FeatureIssue issue in issues)
            {
                if (issue.severity == severity)
                    count++;
            }
            return count;
        }

        private static string NormalizePath(string path)
        {
            return path.Replace("\\", "/");
        }

        private struct CaptureSize
        {
            public readonly int width;
            public readonly int height;

            public CaptureSize(int width, int height)
            {
                this.width = width;
                this.height = height;
            }
        }

        [Serializable]
        public sealed class FeatureAcceptanceReport
        {
            public string generatedAt;
            public string prefabPath;
            public string reportPath;
            public string dataSourcePath;
            public int heroId;
            public string heroName;
            public int heroPic;
            public int heroCount;
            public int interactionChecks;
            public int heroStateScreenshots;
            public int errors;
            public int warnings;
            public List<string> screenshots = new List<string>();
            public List<string> comparisons = new List<string>();
            public List<FeatureIssue> issues = new List<FeatureIssue>();
        }

        [Serializable]
        public sealed class FeatureIssue
        {
            public string severity;
            public string code;
            public string nodePath;
            public string message;
        }

        private sealed class HeroStaticDefinition
        {
            public int id;
            public int pic;
            public int skillId;
            public string feature;
            public string dialogue;
        }
    }
}
