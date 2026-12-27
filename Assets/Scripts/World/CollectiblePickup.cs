using UnityEngine;
using GTA7.Economy;

namespace InfiniteCity.World
{
    /// <summary>Reusable cash pickup. A stable ID prevents duplicate rewards after reload.</summary>
    [RequireComponent(typeof(Collider))]
    public sealed class CollectiblePickup : MonoBehaviour
    {
        [SerializeField,Min(1)] private int reward=50;
        [SerializeField] private string pickupId="street-cache-001";
        [SerializeField] private Wallet wallet;
        [SerializeField] private AudioSource collectAudio;
        private bool collected;
        private void Reset() { GetComponent<Collider>().isTrigger=true; }
        private void OnTriggerEnter(Collider other)
        {
            if(collected || !other.CompareTag("Player")) return;
            if(wallet==null) wallet=FindObjectOfType<Wallet>();
            if(wallet==null || !wallet.Credit(reward,LedgerReason.MissionReward,pickupId,pickupId)) return;
            collected=true;
            if(collectAudio!=null) collectAudio.Play();
            foreach(var renderer in GetComponentsInChildren<Renderer>()) renderer.enabled=false;
            GetComponent<Collider>().enabled=false;
            Destroy(gameObject,collectAudio!=null?collectAudio.clip.length:0f);
        }
    }
}