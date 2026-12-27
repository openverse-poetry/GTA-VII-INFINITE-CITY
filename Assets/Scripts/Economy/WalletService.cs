using System; using System.Collections.Generic; using UnityEngine;
namespace InfiniteCity.Economy {
 [DisallowMultipleComponent] public sealed class WalletService:MonoBehaviour {
  [SerializeField,Min(0)] private int balance=500; private readonly HashSet<string> transactionIds=new HashSet<string>(StringComparer.Ordinal);
  public int Balance=>balance; public event Action<int> BalanceChanged;
  public bool TryCredit(int amount,string transactionId){if(amount<=0||string.IsNullOrWhiteSpace(transactionId)||transactionIds.Contains(transactionId))return false; if(balance>int.MaxValue-amount)return false; transactionIds.Add(transactionId); balance+=amount; BalanceChanged?.Invoke(balance); return true;}
  public bool TryDebit(int amount,string transactionId){if(amount<=0||string.IsNullOrWhiteSpace(transactionId)||transactionIds.Contains(transactionId)||balance<amount)return false; transactionIds.Add(transactionId); balance-=amount; BalanceChanged?.Invoke(balance); return true;}
 }
}