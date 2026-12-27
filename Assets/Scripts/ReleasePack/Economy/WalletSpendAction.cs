using System;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class WalletSpendAction : MonoBehaviour { [SerializeField] GTA7.Economy.Wallet wallet; [SerializeField] long amount=100; public bool Execute(string id)=>wallet&&wallet.Charge(amount,GTA7.Economy.LedgerReason.Adjustment,name,id); } }
