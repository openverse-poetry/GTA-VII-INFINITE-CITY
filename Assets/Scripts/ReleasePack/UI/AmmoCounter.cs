using System;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class AmmoCounter : MonoBehaviour { [SerializeField] UnityEngine.UI.Text label; public void SetAmmo(int magazine,int reserve){if(label)label.text=magazine+" / "+reserve;} } }
