using System;
using System.Collections;
using UnityEngine;

namespace InfiniteCity.Combat
{
    /// <summary>Configurable raycast weapon with magazine, reserve ammo, reload and impact events.</summary>
    public sealed class HitscanWeapon : MonoBehaviour
    {
        [SerializeField] private Camera aimCamera;
        [SerializeField] private Transform muzzle;
        [SerializeField] private LayerMask hitMask = ~0;
        [SerializeField, Min(1f)] private float damage = 25f;
        [SerializeField, Min(1f)] private float range = 120f;
        [SerializeField, Min(.05f)] private float shotsPerSecond = 5f;
        [SerializeField, Min(1)] private int magazineSize = 12;
        [SerializeField, Min(0f)] private float reloadSeconds = 1.4f;
        [SerializeField] private int reserveAmmo = 72;
        [SerializeField] private bool automatic;
        public int AmmoInMagazine { get; private set; }
        public int ReserveAmmo => reserveAmmo;
        public bool IsReloading { get; private set; }
        public event Action<int, int> AmmoChanged;
        public event Action<RaycastHit> Hit;
        private float nextShotAt;
        private Coroutine reloadRoutine;
        private void Awake()
        {
            if (!aimCamera) aimCamera = Camera.main;
            AmmoInMagazine = magazineSize;
        }
        private void Update()
        {
            if (IsReloading || Time.timeScale <= 0f) return;
            bool fire = automatic ? Input.GetButton("Fire1") : Input.GetButtonDown("Fire1");
            if (fire) Fire();
            if (Input.GetKeyDown(KeyCode.R)) Reload();
        }
        public bool Fire()
        {
            if (IsReloading || Time.time < nextShotAt || AmmoInMagazine <= 0 || !aimCamera) return false;
            nextShotAt = Time.time + 1f / shotsPerSecond;
            AmmoInMagazine--;
            Ray ray = aimCamera.ViewportPointToRay(new Vector3(.5f, .5f, 0f));
            if (Physics.Raycast(ray, out RaycastHit hit, range, hitMask, QueryTriggerInteraction.Ignore))
            {
                Damageable target = hit.collider.GetComponentInParent<Damageable>();
                if (target) target.ApplyDamage(damage, gameObject);
                Hit?.Invoke(hit);
            }
            AmmoChanged?.Invoke(AmmoInMagazine, reserveAmmo);
            return true;
        }
        public bool Reload()
        {
            if (IsReloading || AmmoInMagazine >= magazineSize || reserveAmmo <= 0) return false;
            reloadRoutine = StartCoroutine(ReloadRoutine());
            return true;
        }
        private IEnumerator ReloadRoutine()
        {
            IsReloading = true;
            yield return new WaitForSeconds(reloadSeconds);
            int needed = magazineSize - AmmoInMagazine;
            int loaded = Mathf.Min(needed, reserveAmmo);
            AmmoInMagazine += loaded;
            reserveAmmo -= loaded;
            IsReloading = false;
            reloadRoutine = null;
            AmmoChanged?.Invoke(AmmoInMagazine, reserveAmmo);
        }
        public void AddReserveAmmo(int amount)
        {
            if (amount <= 0) return;
            reserveAmmo = Mathf.Min(999, reserveAmmo + amount);
            AmmoChanged?.Invoke(AmmoInMagazine, reserveAmmo);
        }
        private void OnDisable()
        {
            if (reloadRoutine != null) StopCoroutine(reloadRoutine);
            reloadRoutine = null;
            IsReloading = false;
        }
    }
}