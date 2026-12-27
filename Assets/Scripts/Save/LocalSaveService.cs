using System; using System.IO; using UnityEngine;
namespace InfiniteCity.Save {
 [Serializable] public sealed class PlayerSaveData { public int version=1; public Vector3 position; public Quaternion rotation; public int cash; public int wantedLevel; }
 public sealed class LocalSaveService:MonoBehaviour {
  private string SavePath=>Path.Combine(Application.persistentDataPath,"infinite-city-save.json");
  public bool Save(PlayerSaveData data){if(data==null)return false;try{string json=JsonUtility.ToJson(data,true);string temp=SavePath+".tmp";File.WriteAllText(temp,json);if(File.Exists(SavePath))File.Delete(SavePath);File.Move(temp,SavePath);return true;}catch(Exception e){Debug.LogError("Save failed: "+e.Message);return false;}}
  public bool TryLoad(out PlayerSaveData data){data=null;try{if(!File.Exists(SavePath))return false;data=JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(SavePath));return data!=null&&data.version==1;}catch(Exception e){Debug.LogError("Load failed: "+e.Message);return false;}}
 }
}