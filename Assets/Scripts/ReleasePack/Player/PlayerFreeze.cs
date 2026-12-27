using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class PlayerFreeze : MonoBehaviour { [SerializeField] Behaviour[] controls; public void SetFrozen(bool value){foreach(var c in controls)if(c)c.enabled=!value;} } }
