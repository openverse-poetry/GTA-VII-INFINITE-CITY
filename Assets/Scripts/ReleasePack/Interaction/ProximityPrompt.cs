using System;
using System.Collections;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class ProximityPrompt : MonoBehaviour { [SerializeField] UnityEngine.UI.Text label; [SerializeField] string prompt="Press E"; void OnTriggerEnter(Collider c){if(c.CompareTag("Player")&&label)label.text=prompt;} void OnTriggerExit(Collider c){if(c.CompareTag("Player")&&label)label.text="";} } }
