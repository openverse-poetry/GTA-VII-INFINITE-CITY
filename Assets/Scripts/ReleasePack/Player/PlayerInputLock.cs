using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class PlayerInputLock : MonoBehaviour { public static bool Locked{get;private set;} public static void SetLocked(bool value){Locked=value;} public static bool GetKey(KeyCode key)=>!Locked&&Input.GetKey(key); } }
