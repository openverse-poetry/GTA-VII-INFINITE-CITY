using System;
using System.IO;
using UnityEngine;

namespace GTA7.Save
{
    [Serializable] public sealed class SaveEnvelope
    {
        public int schemaVersion = 1;
        public string savedAtUtc;
        public string payload;
        public string checksum;
    }

    /// <summary>Versioned JSON persistence with checksum validation and backup recovery.</summary>
    public sealed class SaveGameService : MonoBehaviour
    {
        [SerializeField] private string slotName = "profile_01";
        [SerializeField, Min(1)] private int currentSchemaVersion = 1;
        private string SavePath => Path.Combine(Application.persistentDataPath, slotName + ".json");
        private string BackupPath => SavePath + ".bak";
        public event Action<string> SaveFailed;
        public event Action<string> LoadFailed;

        public bool Save<T>(T value)
        {
            if (value == null) { SaveFailed?.Invoke("Null save payload."); return false; }
            string temp = SavePath + ".tmp";
            try {
                string payload = JsonUtility.ToJson(value);
                var envelope = new SaveEnvelope { schemaVersion=currentSchemaVersion,
                    savedAtUtc=DateTime.UtcNow.ToString("o"), payload=payload, checksum=Hash(payload) };
                Directory.CreateDirectory(Path.GetDirectoryName(SavePath));
                File.WriteAllText(temp, JsonUtility.ToJson(envelope, true));
                if (File.Exists(SavePath)) File.Copy(SavePath, BackupPath, true);
                if (File.Exists(SavePath)) File.Delete(SavePath);
                File.Move(temp, SavePath);
                return true;
            } catch (Exception ex) { SaveFailed?.Invoke(ex.Message); return false; }
            finally { if (File.Exists(temp)) File.Delete(temp); }
        }

        public bool TryLoad<T>(out T value) where T : class
        {
            value=null;
            if (TryRead(SavePath,out value) || TryRead(BackupPath,out value)) return true;
            LoadFailed?.Invoke("No valid primary or backup save."); return false;
        }

        private bool TryRead<T>(string path,out T value) where T:class
        {
            value=null;
            try {
                if (!File.Exists(path)) return false;
                var e=JsonUtility.FromJson<SaveEnvelope>(File.ReadAllText(path));
                if (e==null || e.schemaVersion>currentSchemaVersion || string.IsNullOrEmpty(e.payload) || Hash(e.payload)!=e.checksum) return false;
                value=JsonUtility.FromJson<T>(e.payload); return value!=null;
            } catch { return false; }
        }

        private static string Hash(string value)
        {
            using (var sha=System.Security.Cryptography.SHA256.Create()) {
                var bytes=sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(value));
                return BitConverter.ToString(bytes).Replace("-","").ToLowerInvariant();
            }
        }
    }
}