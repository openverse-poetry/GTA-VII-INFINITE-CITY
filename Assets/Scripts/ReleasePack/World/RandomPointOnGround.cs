using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class RandomPointOnGround : MonoBehaviour { [SerializeField] LayerMask ground; public bool TryGetPoint(Vector3 origin,float radius,out Vector3 point){Vector2 p=Random.insideUnitCircle*radius;Vector3 start=origin+new Vector3(p.x,50,p.y);if(Physics.Raycast(start,Vector3.down,out var hit,100,ground)){point=hit.point;return true;}point=origin;return false;} } }
