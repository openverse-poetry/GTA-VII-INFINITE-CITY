using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class LightIntensityByHour : MonoBehaviour { [SerializeField] Light target; [SerializeField] AnimationCurve intensity=AnimationCurve.Linear(0,0,1,1); public void SetHour(float hour){if(target)target.intensity=intensity.Evaluate(Mathf.Repeat(hour,24)/24f);} } }
