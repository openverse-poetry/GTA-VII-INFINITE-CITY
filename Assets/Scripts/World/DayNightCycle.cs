using System;
using UnityEngine;

namespace InfiniteCity.World
{
    /// <summary>Deterministic world clock with configurable sunrise, sunset and lighting.</summary>
    [DisallowMultipleComponent]
    public sealed class DayNightCycle : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float fullDaySeconds = 1200f;
        [SerializeField, Range(0f, 24f)] private float startHour = 8f;
        [SerializeField] private bool runClock = true;
        [SerializeField] private Light sun;
        [SerializeField] private AnimationCurve daylight = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
        [SerializeField, Range(0f, 2f)] private float nightIntensity = .08f;
        [SerializeField, Range(0f, 2f)] private float dayIntensity = 1.15f;
        [SerializeField] private Gradient ambientColor = new Gradient();
        public float Hour { get; private set; }
        public int Day { get; private set; } = 1;
        public event Action<int, float> ClockChanged;

        private void Awake() { Hour = Mathf.Repeat(startHour, 24f); ApplyLighting(); }
        private void Update()
        {
            if (!runClock || Time.timeScale <= 0f) return;
            float previous = Hour;
            Hour += 24f * Time.deltaTime / fullDaySeconds;
            if (Hour >= 24f) { Hour %= 24f; Day++; }
            if (Mathf.FloorToInt(previous * 4f) != Mathf.FloorToInt(Hour * 4f))
                ClockChanged?.Invoke(Day, Hour);
            ApplyLighting();
        }
        public void SetTime(int day, float hour)
        {
            Day = Mathf.Max(1, day); Hour = Mathf.Repeat(hour, 24f);
            ApplyLighting(); ClockChanged?.Invoke(Day, Hour);
        }
        private void ApplyLighting()
        {
            float normalized = Hour / 24f;
            float sunAngle = normalized * 360f - 90f;
            if (sun) { sun.transform.rotation = Quaternion.Euler(sunAngle,  dim(25f), 0f); sun.intensity = Mathf.Lerp(nightIntensity, dayIntensity, daylight.Evaluate(Mathf.Clamp01((Hour - 5f) / 14f))); }
            RenderSettings.ambientLight = ambientColor.Evaluate(normalized);
        }
        private static float dim(float value) { return value; }
    }
}