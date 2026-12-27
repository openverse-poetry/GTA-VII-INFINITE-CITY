using System; using System.Collections.Generic; using UnityEngine;
namespace InfiniteCity.Items {
[Serializable] public sealed class InventoryStack { public string itemId; public int quantity; public float unitMassKg; }
[Serializable] public sealed class InventorySaveData { public int schemaVersion=1; public List<InventoryStack> stacks=new List<InventoryStack>(); }
public sealed class PlayerInventory:MonoBehaviour {
 [SerializeField,Min(0)] float maxCarryMassKg=45;
 [SerializeField] List<InventoryStack> stacks=new List<InventoryStack>();
 public IReadOnlyList<InventoryStack> Stacks=>stacks;
 public float CurrentMassKg { get {float total=0;foreach(var s in stacks)if(s!=null)total+=s.unitMassKg*s.quantity;return total;} }
 public bool TryAdd(WorldItemDefinition item,int quantity) {
  if(!item||quantity<=0||!item.canBePickedUp||item.stackLimit<1)return false;
  if(CurrentMassKg+item.massKg*quantity>maxCarryMassKg)return false;
  int remaining=quantity;
  foreach(var stack in stacks)if(stack!=null&&stack.itemId==item.itemId&&stack.quantity<item.stackLimit){int add=Math.Min(remaining,item.stackLimit-stack.quantity);stack.quantity+=add;remaining-=add;if(remaining==0)return true;}
  while(remaining>0){int add=Math.Min(remaining,item.stackLimit);stacks.Add(new InventoryStack{itemId=item.itemId,quantity=add,unitMassKg=item.massKg});remaining-=add;}
  return true;
 }
 public bool TryRemove(string itemId,int quantity) {
  if(string.IsNullOrEmpty(itemId)||quantity<=0)return false;int total=0;foreach(var s in stacks)if(s!=null&&s.itemId==itemId)total+=s.quantity;if(total<quantity)return false;
  int remaining=quantity;for(int i=stacks.Count-1;i>=0&&remaining>0;i--){var s=stacks[i];if(s==null||s.itemId!=itemId)continue;int take=Math.Min(remaining,s.quantity);s.quantity-=take;remaining-=take;if(s.quantity<=0)stacks.RemoveAt(i);}return true;
 }
 public InventorySaveData Capture()=>new InventorySaveData{stacks=new List<InventoryStack>(stacks)};
 public void Restore(InventorySaveData data){stacks.Clear();if(data?.stacks==null)return;foreach(var s in data.stacks)if(s!=null&&s.quantity>0&&s.unitMassKg>=0)stacks.Add(new InventoryStack{itemId=s.itemId,quantity=s.quantity,unitMassKg=s.unitMassKg});}
}
}