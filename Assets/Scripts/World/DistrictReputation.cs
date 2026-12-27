using System;
using System.Collections.Generic;
using UnityEngine;

namespace InfiniteCity.World
{
    public enum DistrictStanding { Hostile, Wary, Neutral, Respected, Trusted }

    /// <summary>Tracks player standing independently for each named city district.</summary>
    public sealed class DistrictReputation : MonoBehaviour
    {
        [Serializable] private sealed class Entry { public string district; [Range(-100,100)] public int score; }
        [SerializeField] private List<Entry> districts = new List<Entry>();
        public event Action<string, int, DistrictStanding> StandingChanged;
        public int GetScore(string district)
        {
            Entry entry = Find(district);
            return entry == null ? 0 : entry.score;
        }
        public DistrictStanding GetStanding(string district) => ToStanding(GetScore(district));
        public int Modify(string district, int delta)
        {
            if (string.IsNullOrWhiteSpace(district)) return 0;
            Entry entry = Find(district);
            if (entry == null) { entry = new Entry { district = district.Trim() }; districts.Add(entry); }
            entry.score = Mathf.Clamp(entry.score + delta, -100, 100);
            StandingChanged?.Invoke(entry.district, entry.score, ToStanding(entry.score));
            return entry.score;
        }
        public IReadOnlyList<string> GetKnownDistricts()
        {
            var result = new List<string>(districts.Count);
            foreach (Entry entry in districts) if (!string.IsNullOrEmpty(entry.district)) result.Add(entry.district);
            return result;
        }
        private Entry Find(string district) => districts.Find(x => string.Equals(x.district, district, StringComparison.OrdinalIgnoreCase));
        private static DistrictStanding ToStanding(int score)
        {
            if (score <= -60) return DistrictStanding.Hostile;
            if (score <= -20) return DistrictStanding.Wary;
            if (score < 20) return DistrictStanding.Neutral;
            if (score < 60) return DistrictStanding.Respected;
            return DistrictStanding.Trusted;
        }
    }
}