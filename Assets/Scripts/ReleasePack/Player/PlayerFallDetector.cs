using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class PlayerFallDetector : MonoBehaviour { [SerializeField] float killY=-30; [SerializeField] UnityEngine.Events.UnityEvent onFall; void Update(){if(transform.position.y<killY)onFall?.Invoke();} } }
