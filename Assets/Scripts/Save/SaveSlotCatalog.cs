using System.IO; using UnityEngine;
namespace InfiniteCity.Save {
 public sealed class SaveSlotCatalog:MonoBehaviour {
  [SerializeField,Min(1)] private int slots=5; private string PathFor(int slot)=>Path.Combine(Application.persistentDataPath,$"slot_{slot}.json");
  public bool Exists(int slot)=>Valid(slot)&&File.Exists(PathFor(slot)); public bool Delete(int slot){if(!Valid(slot)||!File.Exists(PathFor(slot)))return false;File.Delete(PathFor(slot));return true;}
  public string ReadPreview(int slot){if(!Exists(slot))return string.Empty;try{return File.ReadAllText(PathFor(slot));}catch{return string.Empty;}}
  private bool Valid(int slot)=>slot>=0&&slot<slots;
 }
}