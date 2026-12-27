using System;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class AreaNameFade : MonoBehaviour { [SerializeField] CanvasGroup group; [SerializeField] float fadeSpeed=1; float target; void Update(){if(group)group.alpha=Mathf.MoveTowards(group.alpha,target,fadeSpeed*Time.deltaTime);} public void Show(){target=1;} public void Hide(){target=0;} } }
