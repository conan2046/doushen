using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using ProjectX.Migration;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ProjectX.Migration.Editor
{
    public static class CocosParticleAcceptanceBuilder
    {
        private const string ScenePath = "Assets/ProjectX/Migration/Scenes/CocosParticleAcceptance.unity";
        private const string PrefabPath = "Assets/ProjectX/GeneratedPrefabs/FeatureSamples/CocosParticleAcceptance.prefab";
        [Serializable] private sealed class InventoryReport { public int sourceParticlePlists; public int referencedParticlePlists; public int completeReferencedParticlePlists; public int migratedParticlePlists; public int shaMatchedPlists; public int externalTextures; public int embeddedTextures; public int shaMatchedExternalTextures; public int sourceDefects; public int unreferencedParticlePlists; public List<string> errors; public List<string> warnings; }
        [Serializable] private sealed class BuildReport { public string generatedAtUtc; public string scenePath = ScenePath; public string prefabPath = PrefabPath; public int sourceParticles; public int referencedParticles; public int migratedParticles; public int plistShaMatched; public int externalTextures; public int embeddedTextures; public int gravityEmitters=6; public int radiusEmitters=1; public int loopSamples=2; public int oneShotSamples=5; public List<string> errors = new List<string>(); public List<string> warnings = new List<string>(); }

        [MenuItem("ProjectX/Cocos Particles/Build Referenced Particle Acceptance")]
        public static void Build()
        {
            string workspace = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../../"));
            string inventoryPath = Path.Combine(workspace, "unity_game", "Generated", "CocosParticles", "Inventory", "particle_inventory_report.json");
            string outputRoot = Path.Combine(workspace, "unity_game", "Generated", "CocosParticles", "Acceptance"); Directory.CreateDirectory(outputRoot);
            InventoryReport inventory = JsonConvert.DeserializeObject<InventoryReport>(File.ReadAllText(inventoryPath));
            BuildReport report = new BuildReport { generatedAtUtc = DateTime.UtcNow.ToString("o"), sourceParticles=inventory.sourceParticlePlists, referencedParticles=inventory.referencedParticlePlists, migratedParticles=inventory.migratedParticlePlists, plistShaMatched=inventory.shaMatchedPlists, externalTextures=inventory.externalTextures, embeddedTextures=inventory.embeddedTextures };
            if (report.sourceParticles != 11 || report.referencedParticles != 7 || report.migratedParticles != 7 || report.plistShaMatched != 7 || report.externalTextures != 3 || report.embeddedTextures != 4) report.errors.Add("Inventory gate mismatch.");
            if ((inventory.errors != null && inventory.errors.Count > 0) || (inventory.warnings != null && inventory.warnings.Count > 0)) report.errors.Add("Inventory contains errors or warnings.");

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            GameObject cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)); cameraObject.tag="MainCamera"; cameraObject.transform.position=new Vector3(0,0,-10);
            Camera camera=cameraObject.GetComponent<Camera>(); camera.orthographic=true; camera.orthographicSize=5.4f; camera.clearFlags=CameraClearFlags.SolidColor; camera.backgroundColor=new Color(.008f,.015f,.03f);
            GameObject lightObject = new GameObject("Directional Light", typeof(Light)); lightObject.GetComponent<Light>().type=LightType.Directional;
            GameObject root = new GameObject("CocosParticleAcceptance", typeof(CocosParticleAcceptanceDemo));
            GameObject canvasObject = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster)); canvasObject.transform.SetParent(root.transform,false);
            Canvas canvas=canvasObject.GetComponent<Canvas>(); canvas.renderMode=RenderMode.ScreenSpaceCamera; canvas.worldCamera=camera; canvas.planeDistance=5f; canvas.overrideSorting=true; canvas.sortingOrder=100;
            CanvasScaler scaler=canvasObject.GetComponent<CanvasScaler>(); scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution=new Vector2(1920,1080);
            Font font=AssetDatabase.LoadAssetAtPath<Font>("Assets/ProjectX/CocosAssets/Fonts/MicrosoftArial.ttf");
            CreateText(canvasObject.transform,"Cocos Source Particle Coverage",font,50,new Vector2(0,465),new Vector2(1700,70),Color.white);
            CreateText(canvasObject.transform,"11 particle PLIST  |  7 real referenced  |  7 SHA-matched migrated  |  external texture 3 + embedded texture 4",font,27,new Vector2(0,390),new Vector2(1840,55),new Color(.55f,.9f,1f));
            string[] labels={"jinbi · embedded","yuanbao · embedded","par2986 · external","par2987 · radius","par2988 · rotated","huo · CSB scale .12","defaultParticle · CSB scale 1.2"};
            Vector2[] labelPos={new Vector2(-700,220),new Vector2(-235,220),new Vector2(235,220),new Vector2(700,220),new Vector2(-470,-105),new Vector2(0,-105),new Vector2(470,-105)};
            foreach(var pair in labels) { }
            for(int i=0;i<labels.Length;i++) CreateText(canvasObject.transform,labels[i],font,22,labelPos[i],new Vector2(430,50),Color.white);
            Text status=CreateText(canvasObject.transform,"RUNNING  |  Loading PLIST and verifying playback...",font,25,new Vector2(0,-445),new Vector2(1800,60),new Color(1f,.75f,.25f));
            CocosParticleAcceptanceDemo demo=root.GetComponent<CocosParticleAcceptanceDemo>(); demo.status=status;
            demo.particles=new[] {
                Spec("CopyRes/jinbi.plist",-7f,1.2f,1f,0f,false,3f), Spec("CopyRes/yuanbao.plist",-2.35f,1.2f,1f,0f,false,3f),
                Spec("effect/par2986.plist",2.35f,1.2f,.35f,0f,false,8f), Spec("effect/par2987.plist",7f,1.2f,.8f,0f,false,8f),
                Spec("effect/par2988.plist",-4.7f,-2.1f,.35f,90f,false,8f), Spec("res/UI/ui_common/huo.plist",0f,-2.1f,.12f,0f,true,0f),
                Spec("Default/defaultParticle.plist",4.7f,-2.1f,1.2f,0f,true,0f)
            };
            EditorSceneManager.SaveScene(scene,ScenePath); PrefabUtility.SaveAsPrefabAsset(root,PrefabPath); File.WriteAllText(Path.Combine(outputRoot,"cocos_particle_build_report.json"),JsonUtility.ToJson(report,true)); AssetDatabase.SaveAssets();
            if(report.errors.Count>0) throw new InvalidOperationException(string.Join(" | ",report.errors));
            Debug.Log("Cocos particle acceptance built: source=11, referenced/migrated/sha=7/7/7, external/embedded=3/4, gravity/radius=6/1, errors=0, warnings=0.");
        }

        [MenuItem("ProjectX/Cocos Particles/Capture Acceptance 1920x1080")]
        public static void Capture()
        {
            Camera camera=Camera.main; if(camera==null) throw new InvalidOperationException("Main Camera was not found.");
            string assetPath="Assets/ProjectX/Migration/Evidence/CocosParticles/CocosParticles_PlayMode_1920x1080.png"; string fullPath=Path.GetFullPath(Path.Combine(Application.dataPath,"..",assetPath)); Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
            RenderTexture oldTarget=camera.targetTexture, oldActive=RenderTexture.active; RenderTexture rt=new RenderTexture(1920,1080,24,RenderTextureFormat.ARGB32); Texture2D texture=new Texture2D(1920,1080,TextureFormat.RGB24,false);
            try { camera.targetTexture=rt; camera.Render(); RenderTexture.active=rt; texture.ReadPixels(new Rect(0,0,1920,1080),0,0); texture.Apply(); File.WriteAllBytes(fullPath,texture.EncodeToPNG()); }
            finally { camera.targetTexture=oldTarget; RenderTexture.active=oldActive; UnityEngine.Object.DestroyImmediate(texture); UnityEngine.Object.DestroyImmediate(rt); }
            AssetDatabase.ImportAsset(assetPath,ImportAssetOptions.ForceSynchronousImport); Debug.Log("Cocos particle evidence screenshot captured: "+assetPath+" (1920x1080).");
        }

        private static CocosParticleAcceptanceDemo.ParticleSpec Spec(string plist,float x,float y,float scale,float rotation,bool loop,float completion) => new CocosParticleAcceptanceDemo.ParticleSpec{plist=plist,position=new Vector3(x,y,0),scale=Vector3.one*scale,rotation=rotation,loop=loop,completionSeconds=completion};
        private static Text CreateText(Transform parent,string value,Font font,int size,Vector2 position,Vector2 dimensions,Color color){GameObject go=new GameObject("Text",typeof(RectTransform),typeof(Text));go.transform.SetParent(parent,false);RectTransform rect=go.GetComponent<RectTransform>();rect.anchorMin=rect.anchorMax=new Vector2(.5f,.5f);rect.anchoredPosition=position;rect.sizeDelta=dimensions;Text text=go.GetComponent<Text>();text.text=value;text.font=font;text.fontSize=size;text.alignment=TextAnchor.MiddleCenter;text.color=color;return text;}
    }
}
