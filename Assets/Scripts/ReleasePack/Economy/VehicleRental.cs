using System;
using UnityEngine;
namespace InfiniteCity.Generated { public sealed class VehicleRental : MonoBehaviour { [SerializeField] GTA7.Economy.Wallet wallet; [SerializeField] long fee=100; [SerializeField] GameObject vehicle; [SerializeField] Transform spawn; public bool Rent(string tx){if(!wallet||!wallet.Purchase(fee,"rental",tx))return false;if(vehicle&&spawn)Instantiate(vehicle,spawn.position,spawn.rotation);return true;} } }
