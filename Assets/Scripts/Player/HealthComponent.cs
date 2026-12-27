using System;
using UnityEngine;
namespace InfiniteCity.Player {
 [DisallowMultipleComponent] public sealed class HealthComponent : MonoBehaviour {
  [SerializeField, Min(1f)] private float maximumHealth=100f; [SerializeField] private float currentHealth;
  public float CurrentHealth=>currentHealth; public float Normalized=>maximumHealth<=0?0:currentHealth/maximumHealth; public bool IsDead=>currentHealth<=0;
  public event Action<float> HealthChanged; public event Action Died;
  private void Awake(){currentHealth=Mathf.Clamp(currentHealth<=0?maximumHealth:currentHealth,0,maximumHealth);}
  public void Damage(float amount){if(amount<=0||IsDead)return; currentHealth=Mathf.Max(0,currentHealth-amount); HealthChanged?.Invoke(currentHealth); if(IsDead)Died?.Invoke();}
  public void Heal(float amount){if(amount<=0||IsDead)return; currentHealth=Mathf.Min(maximumHealth,currentHealth+amount); HealthChanged?.Invoke(currentHealth);}
  public void ResetHealth(){currentHealth=maximumHealth;HealthChanged?.Invoke(currentHealth);}
 }
}