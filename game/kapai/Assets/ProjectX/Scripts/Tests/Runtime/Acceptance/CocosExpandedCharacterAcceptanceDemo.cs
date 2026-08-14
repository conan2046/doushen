using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.Migration
{
    public sealed class CocosExpandedCharacterAcceptanceDemo : MonoBehaviour
    {
        [Serializable] private sealed class RuntimeReport
        {
            public string generatedAtUtc; public int configured; public int loaded; public int frameSequencePassed; public int directionSamples; public int directionPassed; public int flipPassed; public int transformPassed; public int loopPassed; public int oneShotChecks; public int oneShotCallbacks; public int oneShotLastFrameStops; public List<string> resources=new List<string>(); public List<string> errors=new List<string>(); public List<string>warnings=new List<string>();
        }
        [Serializable] public sealed class Entry { public string category; public CocosAniPlayer player; public Vector2 position; public Vector2 scale; public bool oneShotProbe; }
        public List<Entry> entries=new List<Entry>(); public Text status;
        private IEnumerator Start()
        {
            RuntimeReport report=new RuntimeReport{generatedAtUtc=DateTime.UtcNow.ToString("o"),configured=entries.Count};
            foreach(Entry e in entries)
            {
                CocosAniPlayer p=e.player;report.resources.Add(e.category+":"+p.ResourcePath);if(p.IsLoaded)report.loaded++;else report.errors.Add(p.ResourcePath+": "+p.LoadError);
                int before=p.CurrentActionFrame;p.AdvanceOneFrame();int expected=p.CurrentActionFrameCount>1?1:0;if(before==0&&p.CurrentActionFrame==expected)report.frameSequencePassed++;
                if(p.ActionCount>=5){report.directionSamples++;p.SetAction(4,true);if(p.ActionIndex==4&&p.CurrentActionFrame==0)report.directionPassed++;}
                Vector3 old=p.transform.localScale;p.transform.localScale=new Vector3(-Mathf.Abs(old.x),old.y,old.z);if(p.IsFlippedX)report.flipPassed++;
                RectTransform r=p.transform as RectTransform;if(Vector2.Distance(r.anchoredPosition,e.position)<.01f&&Vector2.Distance(new Vector2(Mathf.Abs(r.localScale.x),Mathf.Abs(r.localScale.y)),e.scale)<.01f)report.transformPassed++;
                p.PlayLoop(0);int start=p.CurrentActionFrame;float loopDeadline=Time.unscaledTime+Mathf.Max(.5f,p.CurrentFrameDuration*5f);while(p.IsPlaying&&p.CurrentActionFrame==start&&p.CurrentActionFrameCount>1&&Time.unscaledTime<loopDeadline)yield return null;if(p.IsPlaying&&(p.CurrentActionFrame!=start||p.CurrentActionFrameCount==1))report.loopPassed++;else report.errors.Add("Loop sample failed: "+p.ResourcePath+" frame="+p.CurrentActionFrame+"/"+p.CurrentActionFrameCount+" duration="+p.CurrentFrameDuration);
            }
            foreach(Entry e in entries)
            {
                if(!e.oneShotProbe)continue;report.oneShotChecks++;bool callback=false;e.player.PlayOnce(0,_=>callback=true);float end=Time.unscaledTime+8f;while(e.player.IsPlaying&&Time.unscaledTime<end)yield return null;if(callback)report.oneShotCallbacks++;if(!e.player.IsPlaying&&e.player.CurrentActionFrame==e.player.CurrentActionFrameCount-1)report.oneShotLastFrameStops++;e.player.PlayLoop(0);
            }
            if(report.loaded!=15)report.errors.Add("Load coverage mismatch: "+report.loaded+"/15");if(report.frameSequencePassed!=15)report.errors.Add("Frame sequence mismatch: "+report.frameSequencePassed+"/15");if(report.directionSamples<3||report.directionPassed!=report.directionSamples)report.errors.Add("Direction action coverage mismatch: "+report.directionPassed+"/"+report.directionSamples);if(report.flipPassed!=15)report.errors.Add("Horizontal flip mismatch: "+report.flipPassed+"/15");if(report.transformPassed!=15)report.errors.Add("Transform mismatch: "+report.transformPassed+"/15");if(report.loopPassed!=15)report.errors.Add("Loop mismatch: "+report.loopPassed+"/15");if(report.oneShotChecks!=3||report.oneShotCallbacks!=3||report.oneShotLastFrameStops!=3)report.errors.Add("One-shot mismatch: checks/callbacks/stops="+report.oneShotChecks+"/"+report.oneShotCallbacks+"/"+report.oneShotLastFrameStops);
            status.text=report.errors.Count==0?"PASS  |  15/15 loaded + frames + transforms + loops + flips  |  direction "+report.directionPassed+"/"+report.directionSamples+"  |  one-shot 3/3":"FAIL  |  "+string.Join(" | ",report.errors);
            string output=Path.GetFullPath(Path.Combine(Application.dataPath,"../../../Generated/CocosAni/ExpandedCharacterCoverage"));Directory.CreateDirectory(output);string screenshot=Path.Combine(Application.dataPath,"ProjectX/Migration/Evidence/ExpandedCharacterCoverage/ExpandedCharacterCoverage_PlayMode_1920x1080.png");Directory.CreateDirectory(Path.GetDirectoryName(screenshot));yield return new WaitForEndOfFrame();Capture(screenshot);File.WriteAllText(Path.Combine(output,"expanded_character_runtime_report.json"),JsonUtility.ToJson(report,true));if(report.errors.Count==0)Debug.Log("Expanded character ANI acceptance passed: loaded/frames/transforms/loops/flips=15/15, direction="+report.directionPassed+"/"+report.directionSamples+", one-shot callbacks/stops=3/3, errors=0, warnings=0.");else Debug.LogError("Expanded character ANI acceptance failed: "+string.Join(" | ",report.errors));
        }
        private static void Capture(string path){Camera camera=Camera.main;RenderTexture old=camera.targetTexture,active=RenderTexture.active;RenderTexture rt=new RenderTexture(1920,1080,24);Texture2D tex=new Texture2D(1920,1080,TextureFormat.RGB24,false);try{camera.targetTexture=rt;camera.Render();RenderTexture.active=rt;tex.ReadPixels(new Rect(0,0,1920,1080),0,0);tex.Apply();File.WriteAllBytes(path,tex.EncodeToPNG());}finally{camera.targetTexture=old;RenderTexture.active=active;Destroy(rt);Destroy(tex);}}
    }
}
