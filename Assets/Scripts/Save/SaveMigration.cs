using System; using UnityEngine;
namespace InfiniteCity.Save {
 [Serializable] public sealed class VersionedSaveEnvelope { public int schemaVersion=2; public string payloadJson; public string savedUtc; }
 public static class SaveMigration {
  public const int CurrentVersion=2;
  public static bool TryMigrate(string json,out string migrated){migrated=null;if(string.IsNullOrWhiteSpace(json))return false;try{var envelope=JsonUtility.FromJson<VersionedSaveEnvelope>(json);if(envelope==null||envelope.schemaVersion<1||envelope.schemaVersion>CurrentVersion)return false;if(envelope.schemaVersion==1){envelope.schemaVersion=2;if(string.IsNullOrEmpty(envelope.savedUtc))envelope.savedUtc=DateTime.UtcNow.ToString("O");}migrated=JsonUtility.ToJson(envelope,true);return true;}catch(Exception){return false;}}
 }
}