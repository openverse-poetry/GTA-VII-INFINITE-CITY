using System;
using System.Collections.Generic;
using UnityEngine;

namespace GTA7.Economy
{
    public enum LedgerReason { MissionReward, Purchase, VehicleRepair, Fine, Sale, Adjustment }
    [Serializable] public sealed class LedgerEntry
    {
        public string transactionId, reference, utc;
        public long delta, balanceAfter;
        public LedgerReason reason;
    }

    /// <summary>Integer-currency account with overdraft prevention and idempotent transactions.</summary>
    public sealed class Wallet : MonoBehaviour
    {
        [SerializeField, Min(0)] private long startingBalance=500;
        [SerializeField] private long balance;
        [SerializeField] private List<LedgerEntry> ledger=new List<LedgerEntry>();
        private readonly HashSet<string> ids=new HashSet<string>();
        public long Balance=>balance;
        public IReadOnlyList<LedgerEntry> Ledger=>ledger;
        public event Action<long,LedgerEntry> BalanceChanged;

        private void Awake()
        {
            if (ledger.Count==0) balance=startingBalance;
            foreach(var e in ledger) if(e!=null && !string.IsNullOrEmpty(e.transactionId)) ids.Add(e.transactionId);
        }
        public bool CanAfford(long amount)=>amount>=0 && balance>=amount;
        public bool Purchase(long price,string itemId,string transactionId)
        {
            if(price<=0) return false;
            return Apply(-price,LedgerReason.Purchase,itemId,transactionId);
        }
        public bool Credit(long amount,LedgerReason reason,string reference,string transactionId)
        {
            if(amount<=0 || reason==LedgerReason.Purchase || reason==LedgerReason.Fine) return false;
            return Apply(amount,reason,reference,transactionId);
        }
        public bool Charge(long amount,LedgerReason reason,string reference,string transactionId)
        {
            if(amount<=0 || reason==LedgerReason.MissionReward || reason==LedgerReason.Sale) return false;
            return Apply(-amount,reason,reference,transactionId);
        }
        private bool Apply(long delta,LedgerReason reason,string reference,string id)
        {
            if(string.IsNullOrWhiteSpace(id) || ids.Contains(id)) return false;
            if(delta<0 && (delta==long.MinValue || balance < -delta)) return false;
            if(delta>0 && balance>long.MaxValue-delta) return false;
            balance+=delta;
            var e=new LedgerEntry { transactionId=id,reference=reference,delta=delta,balanceAfter=balance,reason=reason,utc=DateTime.UtcNow.ToString("o") };
            ledger.Add(e); ids.Add(id); BalanceChanged?.Invoke(balance,e); return true;
        }
    }
}