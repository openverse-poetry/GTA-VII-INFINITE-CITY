using System;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class SaveSlotSelector : MonoBehaviour { [SerializeField] string prefix="save.slot."; public void Select(int slot){PlayerPrefs.SetInt("active.save.slot",Mathf.Max(0,slot));} public string ActiveKey=>prefix+PlayerPrefs.GetInt("active.save.slot",0); } }
