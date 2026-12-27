using System;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class PanelStack : MonoBehaviour { [SerializeField] GameObject[] panels; public void ShowOnly(int index){for(int i=0;i<panels.Length;i++)if(panels[i])panels[i].SetActive(i==index);} } }
