using System.Collections;
using UnityEngine;
using System;
using GTA7.Economy;
using InfiniteCity.World;
using InfiniteCity.Police;
using InfiniteCity.Combat;
using InfiniteCity.Interaction;

namespace InfiniteCity.Generated
{
    public sealed class BreakableProp : MonoBehaviour { [SerializeField] GameObject intact; [SerializeField] GameObject broken; [SerializeField] int hitsRequired=1; int hits; public void Strike(int damage=1){if(!intact||!broken)return;hits+=Mathf.Max(1,damage);if(hits>=hitsRequired){intact.SetActive(false);broken.SetActive(true);}} public void Repair(){hits=0;if(intact)intact.SetActive(true);if(broken)broken.SetActive(false);} }
}
