using System;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;

namespace ProjectX.Migration.Editor
{
    internal static class CocosUiDumpLoader
    {
        public static CocosUiDump Load(string path)
        {
            try
            {
                return JsonConvert.DeserializeObject<CocosUiDump>(File.ReadAllText(path));
            }
            catch (Exception exception)
            {
                Debug.LogError("Cocos UI dump parse failed: " + path + "\n" + exception);
                return null;
            }
        }
    }
}
