using System.Collections.Generic; using UnityEngine;
namespace InfiniteCity.World {
 public sealed class ObjectPool:MonoBehaviour {
  [SerializeField] private GameObject prefab; [SerializeField,Min(1)] private int prewarm=16; private readonly Queue<GameObject> available=new();
  private void Awake(){for(int i=0;i<prewarm;i++)Create();}
  private GameObject Create(){if(prefab==null)return null;var obj=Instantiate(prefab,transform);obj.SetActive(false);available.Enqueue(obj);return obj;}
  public GameObject Get(Vector3 position,Quaternion rotation){GameObject obj=available.Count>0?available.Dequeue():Create();if(obj==null)return null;obj.transform.SetPositionAndRotation(position,rotation);obj.SetActive(true);return obj;}
  public void Release(GameObject obj){if(obj==null)return;obj.SetActive(false);obj.transform.SetParent(transform);available.Enqueue(obj);}
 }
}