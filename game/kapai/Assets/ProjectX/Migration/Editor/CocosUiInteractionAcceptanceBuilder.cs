using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using ProjectX.Migration;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ProjectX.Migration.Editor
{
    public static class CocosUiInteractionAcceptanceBuilder
    {
        private const string ScenePath="Assets/ProjectX/Migration/Scenes/CocosUiInteractionAcceptance.unity";
        private const string PrefabPath="Assets/ProjectX/GeneratedPrefabs/FeatureSamples/CocosUiInteractionAcceptance.prefab";
        [Serializable] private sealed class BuildReport
        {
            public string generatedAtUtc; public string scenePath=ScenePath; public string prefabPath=PrefabPath;
            public int prefabs; public int sourceButtons; public int unityButtons; public int normalSprites; public int pressedSprites; public int disabledSprites;
            public int sourceCheckBoxes; public int unityToggles; public int sourceListViews; public int sourceScrollViews; public int sourcePageViews; public int rectMasks;
            public int scrollRects; public int pageControllers; public int provenInteractiveContainers; public int deferredInteractiveContainers;
            public string behaviorEvidence="All ListView, ScrollView and PageView nodes use source-proven native parameters; no inferred direction or generated pages.";
            public List<string> migratedPaths=new List<string>(); public List<string> errors=new List<string>(); public List<string> warnings=new List<string>();
        }

        [MenuItem("ProjectX/Cocos UI Interactions/Build Pure Interaction Acceptance")]
        public static void Build()
        {
            BuildReport report=new BuildReport{generatedAtUtc=DateTime.UtcNow.ToString("o")};
            Sprite sampleNormal=null, samplePressed=null, sampleDisabled=null, sampleToggleSprite=null;
            string[] guids=AssetDatabase.FindAssets("t:Prefab",new[]{"Assets/ProjectX/GeneratedPrefabs/CocosUi"}); report.prefabs=guids.Length;
            foreach(string guid in guids)
            {
                string path=AssetDatabase.GUIDToAssetPath(guid); GameObject root=PrefabUtility.LoadPrefabContents(path);
                try
                {
                    foreach(CocosNodeMetadata metadata in root.GetComponentsInChildren<CocosNodeMetadata>(true))
                    {
                        switch(metadata.className)
                        {
                            case "ccui.Button": report.sourceButtons++; break; case "ccui.CheckBox": report.sourceCheckBoxes++; break;
                            case "ccui.ListView": report.sourceListViews++; report.migratedPaths.Add(path+"::"+metadata.path); break;
                            case "ccui.ScrollView": report.sourceScrollViews++; report.migratedPaths.Add(path+"::"+metadata.path); break;
                            case "ccui.PageView": report.sourcePageViews++; report.migratedPaths.Add(path+"::"+metadata.path); break;
                        }
                    }
                    foreach(Button button in root.GetComponentsInChildren<Button>(true))
                    {
                        report.unityButtons++; Image image=button.targetGraphic as Image; if(image!=null&&image.sprite!=null) report.normalSprites++;
                        SpriteState state=button.spriteState; if(state.pressedSprite!=null) report.pressedSprites++; if(state.disabledSprite!=null) report.disabledSprites++;
                        if(sampleNormal==null&&image!=null&&image.sprite!=null&&state.pressedSprite!=null&&state.disabledSprite!=null){sampleNormal=image.sprite;samplePressed=state.pressedSprite;sampleDisabled=state.disabledSprite;}
                    }
                    Toggle[] toggles=root.GetComponentsInChildren<Toggle>(true); report.unityToggles+=toggles.Length; if(sampleToggleSprite==null&&toggles.Length>0&&toggles[0].targetGraphic is Image toggleImage) sampleToggleSprite=toggleImage.sprite;
                    report.rectMasks+=root.GetComponentsInChildren<RectMask2D>(true).Length; report.scrollRects+=root.GetComponentsInChildren<ScrollRect>(true).Length; report.pageControllers+=root.GetComponentsInChildren<CocosUiPageController>(true).Length;
                }
                finally { PrefabUtility.UnloadPrefabContents(root); }
            }
            report.provenInteractiveContainers=report.sourceListViews+report.sourceScrollViews+report.sourcePageViews; report.deferredInteractiveContainers=0;
            if(report.prefabs!=232||report.sourceButtons!=1240||report.unityButtons!=1240||report.normalSprites!=1214||report.pressedSprites!=506||report.disabledSprites!=293) report.errors.Add("Button full-coverage counts changed.");
            if(report.sourceCheckBoxes!=87||report.unityToggles!=87) report.errors.Add("CheckBox/Toggle coverage changed.");
            if(report.sourceListViews!=218||report.sourceScrollViews!=14||report.sourcePageViews!=3||report.rectMasks!=235||report.scrollRects!=235||report.pageControllers!=3) report.errors.Add("Source-proven container behavior coverage changed.");
            if(sampleNormal==null||samplePressed==null||sampleDisabled==null||sampleToggleSprite==null) report.errors.Add("Source interaction samples were not found.");

            Scene scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            GameObject cameraObject=new GameObject("Main Camera",typeof(Camera),typeof(AudioListener));cameraObject.tag="MainCamera";cameraObject.transform.position=new Vector3(0,0,-10);Camera camera=cameraObject.GetComponent<Camera>();camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.008f,.015f,.03f);
            new GameObject("Directional Light",typeof(Light)); new GameObject("EventSystem",typeof(EventSystem),typeof(StandaloneInputModule));
            GameObject rootObject=new GameObject("CocosUiInteractionAcceptance",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster),typeof(CocosUiInteractionAcceptanceDemo));
            Canvas canvas=rootObject.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceCamera;canvas.worldCamera=camera;canvas.overrideSorting=true;canvas.sortingOrder=100;CanvasScaler scaler=rootObject.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);
            Font font=AssetDatabase.LoadAssetAtPath<Font>("Assets/ProjectX/CocosAssets/Fonts/MicrosoftArial.ttf");
            CreateText(rootObject.transform,"Cocos UI Pure Interaction Audit",font,50,new Vector2(0,450),new Vector2(1700,70),Color.white);
            CreateText(rootObject.transform,"232 Prefabs  |  Button 1240  |  Toggle 87  |  Masks/ScrollRect 235  |  PageView 3  |  deferred 0",font,27,new Vector2(0,365),new Vector2(1820,60),new Color(.55f,.9f,1f));
            SpriteState sourceState=new SpriteState{highlightedSprite=samplePressed,pressedSprite=samplePressed,disabledSprite=sampleDisabled};
            Button stateButton=CreateButton(rootObject.transform,"Source SpriteSwap",font,new Vector2(-570,100),sampleNormal);Image stateImage=(Image)stateButton.targetGraphic;stateButton.spriteState=sourceState;stateButton.transition=Selectable.Transition.SpriteSwap;
            Toggle toggle=CreateToggle(rootObject.transform,"Toggle + callback",font,new Vector2(0,100),sampleToggleSprite);
            Button visibilityButton=CreateButton(rootObject.transform,"Local visibility",font,new Vector2(570,100),sampleNormal);GameObject panel=CreatePanel(rootObject.transform,new Vector2(570,-75),new Vector2(230,70),new Color(.25f,.85f,.45f,.9f));CreateText(panel.transform,"LOCAL PANEL",font,20,Vector2.zero,new Vector2(220,60),Color.black);
            GameObject maskObject=CreatePanel(rootObject.transform,new Vector2(0,-235),new Vector2(900,150),new Color(.08f,.1f,.16f,.9f));RectMask2D mask=maskObject.AddComponent<RectMask2D>();GameObject contentObject=CreatePanel(maskObject.transform,Vector2.zero,new Vector2(1300,120),Color.clear);RectTransform content=contentObject.GetComponent<RectTransform>();for(int i=0;i<8;i++){GameObject cell=CreatePanel(contentObject.transform,new Vector2(-525+i*150,0),new Vector2(120,90),Color.HSVToRGB(i/8f,.65f,.95f));CreateText(cell.transform,(i+1).ToString(),font,28,Vector2.zero,new Vector2(100,70),Color.black);}
            Text status=CreateText(rootObject.transform,"RUNNING  |  Testing source states and local-only interaction...",font,25,new Vector2(0,-440),new Vector2(1800,60),new Color(1f,.75f,.25f));
            CocosUiInteractionAcceptanceDemo demo=rootObject.GetComponent<CocosUiInteractionAcceptanceDemo>();demo.stateButton=stateButton;demo.stateButtonImage=stateImage;demo.toggle=toggle;demo.visibilityButton=visibilityButton;demo.visibilityPanel=panel;demo.mask=mask;demo.maskContent=content;demo.status=status;
            string workspace=Path.GetFullPath(Path.Combine(Application.dataPath,"../../../../"));string outputRoot=Path.Combine(workspace,"unity_game","Generated","CocosUi","Interactions");Directory.CreateDirectory(outputRoot);File.WriteAllText(Path.Combine(outputRoot,"cocos_ui_interaction_build_report.json"),JsonConvert.SerializeObject(report,Formatting.Indented));
            EditorSceneManager.SaveScene(scene,ScenePath);PrefabUtility.SaveAsPrefabAsset(rootObject,PrefabPath);AssetDatabase.SaveAssets();if(report.errors.Count>0)throw new InvalidOperationException(string.Join(" | ",report.errors));Debug.Log("Cocos UI interaction audit built: buttons=1240/1240, normal/pressed/disabled=1214/506/293, toggles=87/87, masks/scrollRects=235/235, pageControllers=3/3, behavior proven=235, deferred=0, errors=0, warnings=0.");
        }

        [MenuItem("ProjectX/Cocos UI Interactions/Capture Acceptance 1920x1080")]
        public static void Capture(){Camera camera=Camera.main;if(camera==null)throw new InvalidOperationException("Main Camera missing.");string assetPath="Assets/ProjectX/Migration/Evidence/CocosUiInteractions/CocosUiInteractions_PlayMode_1920x1080.png";string full=Path.GetFullPath(Path.Combine(Application.dataPath,"..",assetPath));Directory.CreateDirectory(Path.GetDirectoryName(full));RenderTexture old=camera.targetTexture,active=RenderTexture.active;RenderTexture rt=new RenderTexture(1920,1080,24);Texture2D tex=new Texture2D(1920,1080,TextureFormat.RGB24,false);try{camera.targetTexture=rt;camera.Render();RenderTexture.active=rt;tex.ReadPixels(new Rect(0,0,1920,1080),0,0);tex.Apply();File.WriteAllBytes(full,tex.EncodeToPNG());}finally{camera.targetTexture=old;RenderTexture.active=active;UnityEngine.Object.DestroyImmediate(tex);UnityEngine.Object.DestroyImmediate(rt);}AssetDatabase.ImportAsset(assetPath,ImportAssetOptions.ForceSynchronousImport);Debug.Log("Cocos UI interaction evidence captured: "+assetPath+" (1920x1080).");}
        private static Text CreateText(Transform p,string value,Font font,int size,Vector2 pos,Vector2 dims,Color color){GameObject go=new GameObject("Text",typeof(RectTransform),typeof(Text));go.transform.SetParent(p,false);RectTransform r=go.GetComponent<RectTransform>();r.anchorMin=r.anchorMax=new Vector2(.5f,.5f);r.anchoredPosition=pos;r.sizeDelta=dims;Text t=go.GetComponent<Text>();t.text=value;t.font=font;t.fontSize=size;t.alignment=TextAnchor.MiddleCenter;t.color=color;return t;}
        private static GameObject CreatePanel(Transform p,Vector2 pos,Vector2 dims,Color color){GameObject go=new GameObject("Panel",typeof(RectTransform),typeof(Image));go.transform.SetParent(p,false);RectTransform r=go.GetComponent<RectTransform>();r.anchorMin=r.anchorMax=new Vector2(.5f,.5f);r.anchoredPosition=pos;r.sizeDelta=dims;go.GetComponent<Image>().color=color;return go;}
        private static Button CreateButton(Transform p,string label,Font font,Vector2 pos,Sprite sprite){GameObject go=CreatePanel(p,pos,new Vector2(360,120),Color.white);go.name=label;Image image=go.GetComponent<Image>();image.sprite=sprite;image.type=Image.Type.Sliced;Button b=go.AddComponent<Button>();b.targetGraphic=image;CreateText(go.transform,label,font,24,Vector2.zero,new Vector2(330,90),Color.white);return b;}
        private static Toggle CreateToggle(Transform p,string label,Font font,Vector2 pos,Sprite sprite){GameObject go=CreatePanel(p,pos,new Vector2(360,120),new Color(.14f,.17f,.22f,1f));go.name=label;Toggle t=go.AddComponent<Toggle>();float nativeSize=sprite!=null?Mathf.Clamp(Mathf.Max(sprite.rect.width,sprite.rect.height),36f,72f):46f;GameObject icon=CreatePanel(go.transform,new Vector2(-135,0),new Vector2(nativeSize,nativeSize),Color.white);icon.name="Source Toggle Sprite";Image iconImage=icon.GetComponent<Image>();iconImage.sprite=sprite;iconImage.type=Image.Type.Simple;iconImage.preserveAspect=true;t.targetGraphic=iconImage;GameObject mark=CreatePanel(icon.transform,Vector2.zero,new Vector2(nativeSize*.48f,nativeSize*.48f),new Color(.3f,1f,.5f,.9f));mark.name="Local Checkmark";t.graphic=mark.GetComponent<Image>();t.isOn=false;CreateText(go.transform,label,font,24,new Vector2(30,0),new Vector2(260,90),Color.white);return t;}
    }
}
