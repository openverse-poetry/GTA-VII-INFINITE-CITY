using System;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class ShopInventory : MonoBehaviour { [SerializeField] ShopInventoryItem[] items; public ShopInventoryItem Find(string id){foreach(var i in items)if(i&&i.Id==id)return i;return null;} } }
