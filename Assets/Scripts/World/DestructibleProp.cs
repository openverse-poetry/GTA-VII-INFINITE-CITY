using System; using UnityEngine;
namespace InfiniteCity.World {
 public sealed class DestructibleProp:MonoBehaviour {
  [SerializeField,Min(1)] private float durability=50; [SerializeField] private GameObject intact; [SerializeField] private GameObject destroyed; [SerializeField] private GameObject dropPrefab; public event Action Broken;
  public void ApplyDamage(float amount){if(amount<=0||durability<=0)return;durability-=amount;if(durability>0)return;durability=0;if(intact!=null)intact.SetActive(false);if(destroyed!=null)destroyed.SetActive(true);if(dropPrefab!=null)Instantiate(dropPrefab,transform.position,Quaternion.identity);Broken?.Invoke();}
  public void Repair(float amount){if(amount<=0)return;durability=Mathf.Min(50,durability+amount);if(durability>0){if(intact!=null)intact.SetActive(true);if(destroyed!=null)destroyed.SetActive(false);}}
 }
}