using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class FogController : MonoBehaviour { [SerializeField] float clearDensity=.002f,fogDensity=.025f; public void SetFog(bool value){RenderSettings.fog=value;RenderSettings.fogDensity=value?fogDensity:clearDensity;} } }
