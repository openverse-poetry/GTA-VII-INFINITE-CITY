using System;
using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class TimedDoorLock : MonoBehaviour { [SerializeField] Collider doorCollider; [SerializeField] float unlockSeconds=5; Coroutine task; public void UnlockTemporarily(){if(task!=null)StopCoroutine(task);task=StartCoroutine(Unlock());} System.Collections.IEnumerator Unlock(){if(doorCollider)doorCollider.enabled=false;yield return new WaitForSeconds(unlockSeconds);if(doorCollider)doorCollider.enabled=true;task=null;} } }
