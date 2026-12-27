using System;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class ResetProfile : MonoBehaviour { public void ResetAll(){PlayerPrefs.DeleteAll();PlayerPrefs.Save();} } }
