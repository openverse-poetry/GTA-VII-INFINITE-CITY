using System;
using System.Collections;
using UnityEngine;

namespace InfiniteCity.World
{
    public enum CityEventType { RushHour, NightMarket, StreetRace, PowerOutage, Festival }
    [Serializable] public struct CityEventDefinition
    {
        public CityEventType type;
        [Min(1f)] public float durationSeconds;
        [Min(0f)] public float cooldownSeconds;
    }

    /// <summary>Schedules city-wide timed events and exposes clean start/end hooks for world systems.</summary>
    public sealed class WorldEventDirector : MonoBehaviour
    {
        [SerializeField] private CityEventDefinition[] events;
        [SerializeField, Min(1f)] private float intervalSeconds = 180f;
        [SerializeField] private bool startAutomatically = true;
        public CityEventType? ActiveEvent { get; private set; }
        public float RemainingSeconds { get; private set; }
        public event Action<CityEventType, float> EventStarted;
        public event Action<CityEventType> EventEnded;
        private Coroutine scheduler;
        private float nextAllowedAt;

        private void OnEnable() { if (startAutomatically) scheduler = StartCoroutine(ScheduleLoop()); }
        private void OnDisable()
        {
            if (scheduler != null) StopCoroutine(scheduler);
            scheduler = null;
            EndActiveEvent();
        }
        private IEnumerator ScheduleLoop()
        {
            while (true)
            {
                yield return new WaitForSeconds(intervalSeconds);
                if (ActiveEvent.HasValue || Time.time < nextAllowedAt || events == null || events.Length == 0) continue;
                CityEventDefinition chosen = events[UnityEngine.Random.Range(0, events.Length)];
                StartEvent(chosen);
            }
        }
        public bool StartEvent(CityEventDefinition definition)
        {
            if (ActiveEvent.HasValue || definition.durationSeconds <= 0f || Time.time < nextAllowedAt) return false;
            ActiveEvent = definition.type;
            RemainingSeconds = definition.durationSeconds;
            EventStarted?.Invoke(definition.type, definition.durationSeconds);
            StartCoroutine(RunEvent(definition));
            return true;
        }
        private IEnumerator RunEvent(CityEventDefinition definition)
        {
            while (RemainingSeconds > 0f)
            {
                yield return null;
                if (Time.timeScale > 0f) RemainingSeconds -= Time.deltaTime;
            }
            nextAllowedAt = Time.time + definition.cooldownSeconds;
            EndActiveEvent();
        }
        private void EndActiveEvent()
        {
            if (!ActiveEvent.HasValue) return;
            CityEventType ended = ActiveEvent.Value;
            ActiveEvent = null; RemainingSeconds = 0f;
            EventEnded?.Invoke(ended);
        }
    }
}