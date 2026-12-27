using System;
using System.Collections.Generic;
using UnityEngine;

namespace InfiniteCity.World
{
    [Serializable]
    public sealed class RegionalCityRecord
    {
        public int rank;
        public string id;
        public string cityName;
        public string state;
        public double latitude;
        public double longitude;
        public Vector2 extentKm;
        public int districtCount;

        public Vector2 WorldSizeMeters => extentKm * 1000f;
    }

    [CreateAssetMenu(menuName = "Infinite City/World/Regional City Catalog", fileName = "USNortheastCityCatalog")]
    public sealed class RegionalCityCatalog : ScriptableObject
    {
        [SerializeField] private List<RegionalCityRecord> cities = new List<RegionalCityRecord>();
        public IReadOnlyList<RegionalCityRecord> Cities => cities;

        public RegionalCityRecord Find(string cityId)
        {
            return cities.Find(c => c != null && string.Equals(c.id, cityId, StringComparison.OrdinalIgnoreCase));
        }

        public bool Validate(out string error)
        {
            var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var city in cities)
            {
                if (city == null || string.IsNullOrWhiteSpace(city.id) ||
                    string.IsNullOrWhiteSpace(city.cityName))
                {
                    error = "Every city needs an id and a name.";
                    return false;
                }
                if (!ids.Add(city.id))
                {
                    error = "Duplicate city id: " + city.id;
                    return false;
                }
                if (city.latitude < -90 || city.latitude > 90 || city.longitude < -180 || city.longitude > 180)
                {
                    error = "Invalid WGS84 coordinate for " + city.cityName;
                    return false;
                }
                if (city.extentKm.x <= 0 || city.extentKm.y <= 0)
                {
                    error = "City extents must be positive for " + city.cityName;
                    return false;
                }
            }
            error = null;
            return true;
        }
    }
}