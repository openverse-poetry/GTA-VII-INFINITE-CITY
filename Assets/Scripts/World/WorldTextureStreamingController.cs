using UnityEngine;
namespace InfiniteCity.World {
/// <summary>Applies the project's texture streaming budget and exposes runtime memory diagnostics.</summary>
[DisallowMultipleComponent]
public sealed class WorldTextureStreamingController : MonoBehaviour {
 [SerializeField] WorldContentBudget budget;
 [SerializeField] bool applyOnAwake=true;
 [SerializeField] bool discardUnusedMipsWhenProfiling;
 public long CurrentTextureMemoryBytes { get { return Texture.currentTextureMemory; } }
 public long DesiredTextureMemoryBytes { get { return Texture.desiredTextureMemory; } }
 public long TargetTextureMemoryBytes { get { return Texture.targetTextureMemory; } }
 void Awake(){if(applyOnAwake)ApplyBudget();}
 public void ApplyBudget() {
  if(budget==null)return;
  QualitySettings.streamingMipmapsActive=budget.enableTextureMipStreaming;
  QualitySettings.streamingMipmapsMemoryBudget=Mathf.Max(64,budget.textureMemoryBudgetMb);
  Texture.streamingTextureDiscardUnusedMips=discardUnusedMipsWhenProfiling;
 }
 public string GetMemoryReport() {
  return "Texture memory (MB) current="+(CurrentTextureMemoryBytes/1048576f).ToString("F1")+
   ", desired="+(DesiredTextureMemoryBytes/1048576f).ToString("F1")+
   ", target="+(TargetTextureMemoryBytes/1048576f).ToString("F1")+
   ", budget="+(budget==null?0:budget.textureMemoryBudgetMb);
 }
}
}