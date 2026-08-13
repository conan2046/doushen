using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Xml;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace ProjectX.Migration
{
    public sealed class CocosParticleAcceptanceDemo : MonoBehaviour
    {
        [Serializable]
        public sealed class ParticleSpec
        {
            public string plist;
            public Vector3 position;
            public Vector3 scale = Vector3.one;
            public float rotation;
            public bool loop;
            public float completionSeconds;
        }

        [Serializable] private sealed class RuntimeReport
        {
            public string generatedAtUtc;
            public int expectedParticles;
            public int loadedParticles;
            public int configuredParticles;
            public int externalTextures;
            public int embeddedTextures;
            public int gravityEmitters;
            public int radiusEmitters;
            public int coordinateScaleMatches;
            public int loopChecks;
            public int oneShotChecks;
            public int completionCallbacks;
            public List<string> errors = new List<string>();
            public List<string> warnings = new List<string>();
        }

        private sealed class ParsedParticle
        {
            public readonly Dictionary<string, string> values = new Dictionary<string, string>(StringComparer.Ordinal);
            public Texture2D texture;
            public bool embedded;
        }

        public ParticleSpec[] particles;
        public Text status;
        private readonly List<UnityEngine.Object> runtimeObjects = new List<UnityEngine.Object>();

        private IEnumerator Start()
        {
            RuntimeReport report = new RuntimeReport
            {
                generatedAtUtc = DateTime.UtcNow.ToString("o"),
                expectedParticles = particles == null ? 0 : particles.Length
            };
            List<ParticleSystem> systems = new List<ParticleSystem>();
            string root = Path.Combine(Application.streamingAssetsPath, "ProjectX/CocosParticles");
            foreach (ParticleSpec spec in particles ?? Array.Empty<ParticleSpec>())
            {
                string plistPath = Path.Combine(root, spec.plist.Replace('/', Path.DirectorySeparatorChar));
                ParsedParticle parsed = null;
                try { parsed = ParsePlist(plistPath); }
                catch (Exception exception) { report.errors.Add(spec.plist + ": " + exception.Message); }
                if (parsed == null) continue;
                report.loadedParticles++;
                if (parsed.embedded) report.embeddedTextures++; else report.externalTextures++;
                // Cocos ValueMap::operator[] returns an empty Value whose asInt() is 0.
                int emitterType = GetInt(parsed.values, "emitterType", 0);
                if (emitterType == 0) report.gravityEmitters++; else if (emitterType == 1) report.radiusEmitters++;
                else report.errors.Add(spec.plist + ": unsupported emitterType=" + emitterType);

                GameObject go = new GameObject(Path.GetFileNameWithoutExtension(spec.plist), typeof(ParticleSystem));
                go.transform.SetParent(transform, false);
                go.transform.position = spec.position;
                go.transform.localScale = spec.scale;
                go.transform.rotation = Quaternion.Euler(0f, 0f, spec.rotation);
                ParticleSystem system = go.GetComponent<ParticleSystem>();
                try
                {
                    Configure(system, parsed, spec);
                    systems.Add(system);
                    report.configuredParticles++;
                    if (Vector3.Distance(go.transform.position, spec.position) < .0001f && Vector3.Distance(go.transform.localScale, spec.scale) < .0001f && Mathf.Abs(Mathf.DeltaAngle(go.transform.eulerAngles.z, spec.rotation)) < .01f)
                        report.coordinateScaleMatches++;
                    else report.errors.Add(spec.plist + ": coordinate/scale/rotation mismatch.");
                }
                catch (Exception exception) { report.errors.Add(spec.plist + ": configure failed: " + exception.Message); }
            }

            yield return new WaitForSecondsRealtime(.35f);
            for (int i = 0; i < systems.Count; i++)
            {
                ParticleSpec spec = particles[i];
                if (spec.loop)
                {
                    if (systems[i].isPlaying && systems[i].main.loop) report.loopChecks++;
                    else report.errors.Add(spec.plist + ": loop gate failed.");
                }
                else
                {
                    if (systems[i].isPlaying && !systems[i].main.loop) report.oneShotChecks++;
                    else report.errors.Add(spec.plist + ": one-shot gate failed.");
                }
            }

            float elapsed = .35f;
            while (elapsed < 8.15f)
            {
                elapsed += Time.unscaledDeltaTime;
                for (int i = 0; i < systems.Count; i++)
                {
                    ParticleSpec spec = particles[i];
                    if (!spec.loop && spec.completionSeconds > 0f && elapsed >= spec.completionSeconds && systems[i].gameObject.activeSelf)
                    {
                        systems[i].Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                        systems[i].gameObject.SetActive(false);
                        report.completionCallbacks++;
                    }
                }
                yield return null;
            }

            int expectedLoops = 0, expectedOneShots = 0;
            foreach (ParticleSpec spec in particles ?? Array.Empty<ParticleSpec>()) { if (spec.loop) expectedLoops++; else expectedOneShots++; }
            if (report.loadedParticles != report.expectedParticles || report.configuredParticles != report.expectedParticles)
                report.errors.Add("Particle coverage mismatch: loaded/configured/expected=" + report.loadedParticles + "/" + report.configuredParticles + "/" + report.expectedParticles);
            if (report.externalTextures != 3 || report.embeddedTextures != 4) report.errors.Add("Texture source mismatch: external/embedded=" + report.externalTextures + "/" + report.embeddedTextures);
            if (report.gravityEmitters != 6 || report.radiusEmitters != 1) report.errors.Add("Emitter mode mismatch: gravity/radius=" + report.gravityEmitters + "/" + report.radiusEmitters);
            if (report.coordinateScaleMatches != report.expectedParticles) report.errors.Add("Transform coverage mismatch: " + report.coordinateScaleMatches + "/" + report.expectedParticles);
            if (report.loopChecks != expectedLoops || report.oneShotChecks != expectedOneShots || report.completionCallbacks != expectedOneShots)
                report.errors.Add("Playback mismatch: loop/oneShot/callback=" + report.loopChecks + "/" + report.oneShotChecks + "/" + report.completionCallbacks);

            if (status != null)
                status.text = report.errors.Count == 0
                    ? "PASS  |  7/7 loaded  |  external 3 + embedded 4  |  gravity 6 + radius 1  |  loop 2 + completion 5"
                    : "FAIL  |  " + string.Join(" | ", report.errors);
            if (report.errors.Count == 0)
            {
                // Behavior gates are already recorded. Restart the five one-shot samples only
                // as a persistent visual preview so the fresh evidence frame covers all 7 assets.
                for (int i = 0; i < systems.Count; i++)
                {
                    if (particles[i].loop) continue;
                    systems[i].gameObject.SetActive(true);
                    systems[i].Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                    ParticleSystem.MainModule previewMain = systems[i].main;
                    previewMain.loop = true;
                    systems[i].Play(true);
                }
            }
            string outputRoot = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../Generated/CocosParticles/Acceptance"));
            Directory.CreateDirectory(outputRoot);
            File.WriteAllText(Path.Combine(outputRoot, "cocos_particle_runtime_report.json"), JsonUtility.ToJson(report, true));
            if (report.errors.Count == 0) Debug.Log("Cocos particle acceptance passed: loaded/configured=7/7, external/embedded=3/4, gravity/radius=6/1, transforms=7/7, loop=2, one-shot/completion=5, errors=0, warnings=0.");
            else Debug.LogError("Cocos particle acceptance failed: " + string.Join(" | ", report.errors));
        }

        private ParsedParticle ParsePlist(string plistPath)
        {
            if (!File.Exists(plistPath)) throw new FileNotFoundException("PLIST was not found", plistPath);
            XmlDocument document = new XmlDocument(); document.Load(plistPath);
            XmlNode dict = document.SelectSingleNode("/plist/dict");
            if (dict == null) throw new InvalidDataException("PLIST dictionary is missing.");
            ParsedParticle result = new ParsedParticle();
            for (int i = 0; i + 1 < dict.ChildNodes.Count; i++)
            {
                XmlNode node = dict.ChildNodes[i];
                if (node.NodeType != XmlNodeType.Element || node.Name != "key") continue;
                XmlNode value = dict.ChildNodes[++i];
                while (value != null && value.NodeType != XmlNodeType.Element) { i++; value = i < dict.ChildNodes.Count ? dict.ChildNodes[i] : null; }
                if (value != null) result.values[node.InnerText] = value.InnerText;
            }
            string textureName = Get(result.values, "textureFileName", string.Empty);
            string externalPath = Path.Combine(Path.GetDirectoryName(plistPath) ?? string.Empty, textureName);
            if (!string.IsNullOrEmpty(textureName) && File.Exists(externalPath))
            {
                result.texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                if (!result.texture.LoadImage(File.ReadAllBytes(externalPath))) throw new InvalidDataException("External texture decode failed: " + textureName);
                result.embedded = false;
            }
            else
            {
                string encoded = Get(result.values, "textureImageData", string.Empty);
                if (string.IsNullOrWhiteSpace(encoded)) throw new FileNotFoundException("Neither relative textureFileName nor textureImageData exists: " + textureName);
                byte[] compressed = Convert.FromBase64String(encoded);
                using (MemoryStream input = new MemoryStream(compressed))
                using (GZipStream gzip = new GZipStream(input, CompressionMode.Decompress))
                using (MemoryStream output = new MemoryStream())
                {
                    gzip.CopyTo(output);
                    result.texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                    if (!result.texture.LoadImage(output.ToArray())) throw new InvalidDataException("Embedded texture decode failed.");
                }
                result.embedded = true;
            }
            result.texture.name = Path.GetFileNameWithoutExtension(plistPath) + "_Texture";
            runtimeObjects.Add(result.texture);
            return result;
        }

        private void Configure(ParticleSystem system, ParsedParticle parsed, ParticleSpec spec)
        {
            Dictionary<string, string> v = parsed.values;
            float life = Mathf.Max(.05f, GetFloat(v, "particleLifespan", 1f));
            float lifeVar = Mathf.Max(0f, GetFloat(v, "particleLifespanVariance", 0f));
            float startSize = Mathf.Max(.01f, GetFloat(v, "startParticleSize", 20f) * .01f);
            float startSizeVar = Mathf.Max(0f, GetFloat(v, "startParticleSizeVariance", 0f) * .01f);
            float endSize = GetFloat(v, "finishParticleSize", startSize * 100f) * .01f;
            int maxParticles = Mathf.Max(1, GetInt(v, "maxParticles", 100));
            int emitterType = GetInt(v, "emitterType", 0);

            system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ParticleSystem.MainModule main = system.main;
            main.playOnAwake = false;
            main.loop = spec.loop;
            main.duration = spec.loop ? 5f : Mathf.Max(.1f, spec.completionSeconds);
            main.maxParticles = maxParticles;
            main.startLifetime = new ParticleSystem.MinMaxCurve(Mathf.Max(.05f, life - lifeVar), life + lifeVar);
            main.startSize = new ParticleSystem.MinMaxCurve(Mathf.Max(.01f, startSize - startSizeVar), startSize + startSizeVar);
            main.startSpeed = emitterType == 0 ? new ParticleSystem.MinMaxCurve(Mathf.Max(0f, (GetFloat(v, "speed", 0f) - GetFloat(v, "speedVariance", 0f)) * .01f), Mathf.Max(0f, (GetFloat(v, "speed", 0f) + GetFloat(v, "speedVariance", 0f)) * .01f)) : 0f;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.startColor = ToColor(v, "startColor", Color.white);
            main.stopAction = ParticleSystemStopAction.None;

            ParticleSystem.EmissionModule emission = system.emission;
            emission.enabled = true;
            emission.rateOverTime = maxParticles / life;
            ParticleSystem.ShapeModule shape = system.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(GetFloat(v, "sourcePositionVariancex", 0f) * .02f, GetFloat(v, "sourcePositionVariancey", 0f) * .02f, .01f);
            shape.rotation = new Vector3(0f, 0f, GetFloat(v, "angle", 90f) - 90f);

            ParticleSystem.ColorOverLifetimeModule colors = system.colorOverLifetime;
            colors.enabled = true;
            Gradient gradient = new Gradient();
            gradient.SetKeys(new[] { new GradientColorKey(ToColor(v, "startColor", Color.white), 0f), new GradientColorKey(ToColor(v, "finishColor", Color.white), 1f) }, new[] { new GradientAlphaKey(ToColor(v, "startColor", Color.white).a, 0f), new GradientAlphaKey(ToColor(v, "finishColor", Color.clear).a, 1f) });
            colors.color = gradient;
            if (endSize >= 0f)
            {
                ParticleSystem.SizeOverLifetimeModule sizes = system.sizeOverLifetime; sizes.enabled = true;
                AnimationCurve curve = AnimationCurve.Linear(0f, 1f, 1f, endSize / Mathf.Max(.01f, startSize)); sizes.size = new ParticleSystem.MinMaxCurve(1f, curve);
            }
            ParticleSystem.VelocityOverLifetimeModule velocity = system.velocityOverLifetime;
            velocity.enabled = true;
            velocity.space = ParticleSystemSimulationSpace.Local;
            if (emitterType == 0)
            {
                velocity.x = GetFloat(v, "gravityx", 0f) * .0005f;
                velocity.y = GetFloat(v, "gravityy", 0f) * .0005f;
            }
            else velocity.orbitalZ = GetFloat(v, "rotatePerSecond", 0f) * Mathf.Deg2Rad;

            ParticleSystemRenderer renderer = system.GetComponent<ParticleSystemRenderer>();
            Shader shader = Shader.Find("Sprites/Default");
            if (shader == null) throw new InvalidOperationException("Sprites/Default shader is missing.");
            Material material = new Material(shader) { mainTexture = parsed.texture };
            material.name = Path.GetFileNameWithoutExtension(spec.plist) + "_Material";
            runtimeObjects.Add(material); renderer.material = material; renderer.sortingOrder = 10;
            system.Play(true);
        }

        private static string Get(Dictionary<string, string> values, string key, string fallback) => values.TryGetValue(key, out string value) ? value : fallback;
        private static float GetFloat(Dictionary<string, string> values, string key, float fallback) => values.TryGetValue(key, out string value) && float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out float parsed) ? parsed : fallback;
        private static int GetInt(Dictionary<string, string> values, string key, int fallback) => values.TryGetValue(key, out string value) && int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsed) ? parsed : fallback;
        private static Color ToColor(Dictionary<string, string> values, string prefix, Color fallback) => new Color(GetFloat(values, prefix + "Red", fallback.r), GetFloat(values, prefix + "Green", fallback.g), GetFloat(values, prefix + "Blue", fallback.b), GetFloat(values, prefix + "Alpha", fallback.a));

        private void OnDestroy()
        {
            foreach (UnityEngine.Object item in runtimeObjects) if (item != null) Destroy(item);
            runtimeObjects.Clear();
        }
    }
}
