using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace ProjectX.Migration
{
    public static class CocosSceneEffectData
    {
        [Serializable]
        public sealed class Record
        {
            public uint id;
            public uint mapId;
            public string effectName;
            public List<Vector2> positions = new List<Vector2>();
        }

        public static List<Record> Parse(byte[] bytes)
        {
            if (bytes == null || bytes.Length < 4)
                throw new InvalidDataException("effect_scene.dat is empty or truncated.");

            List<Record> records = new List<Record>();
            using (MemoryStream stream = new MemoryStream(bytes, false))
            using (BinaryReader reader = new BinaryReader(stream, Encoding.UTF8))
            {
                uint count = reader.ReadUInt32();
                for (uint index = 0; index < count; index++)
                {
                    Record record = new Record
                    {
                        id = reader.ReadUInt32(),
                        mapId = reader.ReadUInt32(),
                        effectName = ReadUtf8(reader)
                    };
                    string encodedPositions = ReadUtf8(reader);
                    string[] entries = encodedPositions.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (string entry in entries)
                    {
                        string[] axes = entry.Split('-');
                        if (axes.Length != 2 ||
                            !float.TryParse(axes[0], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float x) ||
                            !float.TryParse(axes[1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float y))
                            throw new InvalidDataException("Invalid effect_scene position: " + entry);
                        record.positions.Add(new Vector2(x, y));
                    }
                    records.Add(record);
                }

                if (stream.Position != stream.Length)
                    throw new InvalidDataException("effect_scene.dat contains unread trailing bytes: " + (stream.Length - stream.Position));
            }
            return records;
        }

        private static string ReadUtf8(BinaryReader reader)
        {
            ushort length = reader.ReadUInt16();
            byte[] value = reader.ReadBytes(length);
            if (value.Length != length) throw new EndOfStreamException("Truncated UTF-8 string in effect_scene.dat.");
            return Encoding.UTF8.GetString(value);
        }
    }
}
