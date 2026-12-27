using System;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class WantedStars : MonoBehaviour { [SerializeField] UnityEngine.UI.Text label; public void SetWanted(int level){if(label)label.text=new string('★',Mathf.Clamp(level,0,5));} } }
