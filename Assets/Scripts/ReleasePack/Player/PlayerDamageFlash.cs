using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class PlayerDamageFlash : MonoBehaviour { [SerializeField] Renderer[] renderers; [SerializeField] Color flash=Color.red; [SerializeField] float duration=.15f; public void Play(){StartCoroutine(Flash());} System.Collections.IEnumerator Flash(){foreach(var r in renderers)if(r)r.material.color=flash;yield return new WaitForSeconds(duration);foreach(var r in renderers)if(r)r.material.color=Color.white;} } }
