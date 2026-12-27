using System.Collections.Generic; using UnityEngine;
namespace InfiniteCity.World {
public sealed class InstancedPropBatch:MonoBehaviour {
 [SerializeField] Mesh mesh; [SerializeField] Material material; [SerializeField] int submeshIndex; [SerializeField] bool castShadows=true,receiveShadows=true;
 [SerializeField] List<Matrix4x4> transforms=new List<Matrix4x4>();
 readonly Matrix4x4[] batch=new Matrix4x4[1023]; MaterialPropertyBlock properties;
 public int Count=>transforms.Count;
 void OnEnable(){properties=new MaterialPropertyBlock();}
 public void SetInstances(IList<Matrix4x4> matrices){transforms.Clear();if(matrices!=null)transforms.AddRange(matrices);}
 public void AddInstance(Matrix4x4 matrix)=>transforms.Add(matrix);
 void LateUpdate(){
  if(!mesh||!material||!material.enableInstancing||transforms.Count==0)return;
  for(int start=0;start<transforms.Count;start+=batch.Length){int count=Mathf.Min(batch.Length,transforms.Count-start);for(int i=0;i<count;i++)batch[i]=transforms[start+i];
   Graphics.DrawMeshInstanced(mesh,submeshIndex,material,batch,count,properties,castShadows?UnityEngine.Rendering.ShadowCastingMode.On:UnityEngine.Rendering.ShadowCastingMode.Off,receiveShadows,gameObject.layer,null,LightProbeUsage.BlendProbes);
  }
 }
}
}