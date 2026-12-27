using System; using System.Collections.Generic; using UnityEngine;
namespace InfiniteCity.Economy {
 [Serializable] public sealed class ShopItem { public string id; public int price; public int stock; }
 public sealed class ShopInventory:MonoBehaviour {
  [SerializeField] private ShopItem[] items; private readonly Dictionary<string,ShopItem> lookup=new(); public event Action<string,int> StockChanged;
  private void Awake(){lookup.Clear();if(items!=null)foreach(var item in items)if(item!=null&&!string.IsNullOrWhiteSpace(item.id)&&!lookup.ContainsKey(item.id))lookup.Add(item.id,item);}
  public bool TryPurchase(string id,int quantity=1){if(quantity<=0||!lookup.TryGetValue(id,out var item)||item.stock<quantity)return false;item.stock-=quantity;StockChanged?.Invoke(id,item.stock);return true;}
  public int GetStock(string id)=>lookup.TryGetValue(id,out var item)?item.stock:0;
 }
}