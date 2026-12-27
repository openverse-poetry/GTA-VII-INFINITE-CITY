using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class SpawnOnStart : MonoBehaviour { [SerializeField] GameObject prefab; [SerializeField] int count=1; [SerializeField] float radius=3; void Start(){if(!prefab)return;for(int i=0;i<Mathf.Clamp(count,0,100);i++){Vector2 p=Random.insideUnitCircle*radius;Instantiate(prefab,transform.position+new Vector3(p.x,0,p.y),Random.rotation);}} } }
