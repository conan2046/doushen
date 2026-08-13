using System;
using System.Collections.Generic;
using System.IO;
using ProjectX.Migration;
using UnityEditor;
using UnityEngine;

namespace ProjectX.Migration.Editor
{
    public static class CocosModelAniSourceVerifier
    {
        [Serializable]
        private sealed class Report
        {
            public string generatedAtUtc;
            public string sourceModelAni;
            public string sourceImodAnim;
            public int mountConfigCount;
            public int matrixPassed;
            public int matrixTotal;
            public List<string> resourceChecks = new List<string>();
            public List<TimingCheck> timingChecks = new List<TimingCheck>();
            public List<string> errors = new List<string>();
        }

        [Serializable]
        private sealed class TimingCheck
        {
            public string resource;
            public int finalDurationByte;
            public float expectedSeconds;
            public float actualSeconds;
        }

        private static readonly int[] ExpectedActions = { 0, 1, 0, 4, 3, 2, 3, 4 };
        private static readonly int[] ExpectedWingZ = { 0, 0, 0, 2, 2, 2, 2, 2 };
        private static readonly bool[] ExpectedFlip = { false, false, true, true, true, false, false, false };

        [MenuItem("ProjectX/Cocos ANI/Verify ModelAni Source Equivalence")]
        public static void Verify()
        {
            Report report = new Report
            {
                generatedAtUtc = DateTime.UtcNow.ToString("o"),
                sourceModelAni = "client/ProjectX/frameworks/runtime-src/Classes/Game/MapObj/ModelAni..cpp",
                sourceImodAnim = "client/ProjectX/frameworks/runtime-src/Classes/Game/Player/ImodAnim.cpp",
                matrixTotal = 16
            };
            string output = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "..", "Generated", "CocosAni", "Composite"));
            GameObject root = new GameObject("ModelAniSourceVerifier", typeof(RectTransform), typeof(CocosModelAniPlayer));
            try
            {
                Dictionary<int, CocosMountData> mounts = CocosMountData.LoadAll();
                report.mountConfigCount = mounts.Count;
                Check(mounts.TryGetValue(1, out CocosMountData mount), "mount_client.dat has no id=1", report);
                if (mount == null) throw new InvalidOperationException("Cannot continue without mount id=1.");

                CocosModelAniPlayer model = root.GetComponent<CocosModelAniPlayer>();
                VerifyResources(model, mount, report);
                VerifyMatrix(model, report);
                VerifyTiming(model, report);
            }
            catch (Exception exception)
            {
                report.errors.Add(exception.ToString());
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(root);
                Directory.CreateDirectory(output);
                File.WriteAllText(Path.Combine(output, "modelani_source_equivalence_report.json"), JsonUtility.ToJson(report, true));
            }

            if (report.errors.Count > 0)
                throw new InvalidOperationException("ModelAni source equivalence failed: " + string.Join(" | ", report.errors));
            Debug.Log("ModelAni source equivalence passed: " + report.matrixPassed + "/" + report.matrixTotal);
        }

        private static void VerifyResources(CocosModelAniPlayer model, CocosMountData mount, Report report)
        {
            Check(model.Configure(1, 0, 1, 1, CocosModelFace.Down, false), model.LoadError, report);
            ExpectPath(model.BodyLayer, "hero/Z_0_fd", "hero/Z_0_fd", report);
            ExpectPath(model.WeaponLayer, "hero/Z_1_d_fd", "hero/Z_1_d_fd", report);
            ExpectPath(model.WingLayer, "Wings/Z_1_zd", "Wings/W_1_zd", report);

            Check(model.Configure(1, 0, 1, 1, CocosModelFace.Down, true), model.LoadError, report);
            ExpectPath(model.BodyLayer, "hero/Z_0_pb", "hero/Z_0_pb", report);
            ExpectPath(model.WeaponLayer, "hero/Z_1_d_pb", "hero/Z_1_d_pb", report);
            ExpectPath(model.WingLayer, "Wings/Z_1_pb", "Wings/W_1_pb", report);

            string suffix = mount.SharesStandAndRun ? "zd" : "pb";
            Check(model.Configure(1, 1, 1, 1, CocosModelFace.Down, true), model.LoadError, report);
            ExpectPath(model.BodyLayer, "Ride/Z_0_" + mount.ani + suffix, "Ride/Z_0_" + mount.png + suffix, report);
            ExpectPath(model.WeaponLayer, "Ride/Z_1_d_" + mount.ani + suffix, "Ride/Z_1_d_" + mount.png + suffix, report);
            ExpectPath(model.RideLayer, "Ride/R_" + mount.ani + suffix, "Ride/R_" + mount.ani + suffix, report);
            ExpectPath(model.WingLayer, "Wings/Z_1_" + mount.ani + suffix, "Wings/W_1_" + suffix, report);
        }

        private static void VerifyMatrix(CocosModelAniPlayer model, Report report)
        {
            foreach (int mountId in new[] { 0, 1 })
            {
                for (int i = 0; i < 8; i++)
                {
                    CocosModelFace face = (CocosModelFace)i;
                    int before = report.errors.Count;
                    Check(model.Configure(1, mountId, 1, 1, face, false), model.LoadError, report);
                    Check(model.BodyLayer.ActionIndex == ExpectedActions[i], face + " body action", report);
                    Check(model.WeaponLayer.ActionIndex == ExpectedActions[i], face + " weapon action", report);
                    Check(model.WingLayer.ActionIndex == ExpectedActions[i], face + " wing action", report);
                    Check(model.BodyLayer.IsFlippedX == ExpectedFlip[i], face + " body flip", report);
                    Check(model.WeaponLayer.IsFlippedX == ExpectedFlip[i], face + " weapon flip", report);
                    Check(model.WingLayer.IsFlippedX == ExpectedFlip[i], face + " wing flip", report);
                    Check(model.WeaponZOrder == 1, face + " weapon ZOrder", report);
                    Check(model.WingZOrder == ExpectedWingZ[i], face + " wing ZOrder", report);
                    Check(((RectTransform)model.BodyLayer.transform).anchoredPosition == Vector2.zero, face + " body origin", report);
                    Check(((RectTransform)model.WeaponLayer.transform).anchoredPosition == Vector2.zero, face + " weapon origin", report);
                    Check(((RectTransform)model.WingLayer.transform).anchoredPosition == Vector2.zero, face + " wing origin", report);
                    if (mountId == 0) Check(!model.RideLayer.gameObject.activeSelf, face + " unexpected ride", report);
                    else Check(model.RideLayer.gameObject.activeSelf && model.RideLayer.ActionIndex == ExpectedActions[i], face + " ride action", report);
                    if (report.errors.Count == before) report.matrixPassed++;
                }
            }
        }

        private static void VerifyTiming(CocosModelAniPlayer model, Report report)
        {
            Check(model.Configure(1, 1, 1, 1, CocosModelFace.Down, false), model.LoadError, report);
            foreach (CocosAniPlayer layer in new[] { model.BodyLayer, model.WeaponLayer, model.WingLayer, model.RideLayer, model.ArtifactLayer })
            {
                string file = Path.Combine(Application.streamingAssetsPath, CocosAniPlayer.StreamingRoot, layer.ResourcePath + ".ani");
                int raw = ReadFinalDuration(File.ReadAllBytes(file));
                float expected = (raw == 1 ? 5 : Math.Max(1, raw)) * CocosAniData.FrameRate;
                report.timingChecks.Add(new TimingCheck { resource = layer.ResourcePath, finalDurationByte = raw, expectedSeconds = expected, actualSeconds = layer.CurrentFrameDuration });
                Check(Mathf.Abs(expected - layer.CurrentFrameDuration) < 0.00001f, layer.ResourcePath + " timing", report);
            }

            float delta = model.WingLayer.CurrentFrameDuration * 4f + 0.00001f;
            int rideExpected = Mathf.FloorToInt(delta / model.RideLayer.CurrentFrameDuration);
            int artifactExpected = Mathf.FloorToInt(delta / model.ArtifactLayer.CurrentFrameDuration);
            model.Tick(delta);
            Check(model.SynchronizedTicks == 4, "body/wing shared clock tick count", report);
            Check(model.BodyLayer.CurrentActionFrame == 4 && model.WeaponLayer.CurrentActionFrame == 4 && model.WingLayer.CurrentActionFrame == 4, "body/weapon/wing did not advance together", report);
            Check(model.RideLayer.CurrentActionFrame == rideExpected, "ride independent clock", report);
            Check(model.ArtifactLayer.CurrentActionFrame == artifactExpected, "artifact independent clock", report);
        }

        private static int ReadFinalDuration(byte[] bytes)
        {
            int p = 0;
            int modules = bytes[p++];
            p += modules * 8;
            int frames = bytes[p++];
            for (int i = 0; i < frames; i++) p += 1 + bytes[p] * 6;
            int actions = bytes[p++];
            int final = 0;
            for (int i = 0; i < actions; i++)
            {
                int count = bytes[p++];
                for (int j = 0; j < count; j++) { p++; final = bytes[p++]; }
            }
            CheckParserConsumed(p, bytes.Length);
            return final;
        }

        private static void CheckParserConsumed(int consumed, int length)
        {
            if (consumed != length) throw new InvalidDataException("Independent ANI parser did not consume the complete file.");
        }

        private static void ExpectPath(CocosAniPlayer layer, string ani, string png, Report report)
        {
            Check(layer.ResourcePath == ani, "ANI path: " + layer.ResourcePath + " != " + ani, report);
            Check(layer.TextureResourcePath == png, "PNG path: " + layer.TextureResourcePath + " != " + png, report);
            report.resourceChecks.Add(layer.gameObject.name + ": " + ani + ".ani | " + png + ".png");
        }

        private static void Check(bool condition, string error, Report report)
        {
            if (!condition) report.errors.Add(error);
        }
    }
}
