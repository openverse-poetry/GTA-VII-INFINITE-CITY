using System;
using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class KeypadLock : MonoBehaviour { [SerializeField] string code="1234"; [SerializeField] UnityEngine.Events.UnityEvent unlocked; public bool TryCode(string input){if(input!=code)return false;unlocked?.Invoke();return true;} } }
