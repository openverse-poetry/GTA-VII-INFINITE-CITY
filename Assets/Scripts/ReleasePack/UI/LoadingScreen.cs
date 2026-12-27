using System;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class LoadingScreen : MonoBehaviour { [SerializeField] GameObject panel; public void Show(bool value){if(panel)panel.SetActive(value);} } }
