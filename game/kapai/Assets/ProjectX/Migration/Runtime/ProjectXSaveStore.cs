using System;
using System.IO;
using System.Text;

namespace ProjectX.Migration
{
    /// <summary>
    /// 单机存档的最小底层接口。领域服务只依赖它，不直接依赖 JsonUtility 或 Easy Save 3。
    /// 开发期使用明文 JSON 便于验数；安装 ES3 后新增适配器即可切换 AES，不需要改背包等业务脚本。
    /// </summary>
    public interface IProjectXSaveStore
    {
        string Location { get; }
        bool Exists { get; }
        string Read();
        void Write(string content);
    }

    /// <summary>当前开发阶段的 UTF-8 明文 JSON 实现，写入采用临时文件替换，避免半写存档。</summary>
    public sealed class ProjectXJsonFileSaveStore : IProjectXSaveStore
    {
        public ProjectXJsonFileSaveStore(string path)
        {
            Location = string.IsNullOrWhiteSpace(path) ? throw new ArgumentNullException(nameof(path)) : path;
        }

        public string Location { get; }
        public bool Exists => File.Exists(Location);
        public string Read() => File.ReadAllText(Location, Encoding.UTF8);

        public void Write(string content)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Location));
            string temporary = Location + ".tmp";
            File.WriteAllText(temporary, content, new UTF8Encoding(false));
            if (!File.Exists(Location))
            {
                File.Move(temporary, Location);
                return;
            }

            string backup = Location + ".replace-backup";
            try { File.Replace(temporary, Location, backup); }
            finally { if (File.Exists(backup)) File.Delete(backup); }
        }
    }
}
