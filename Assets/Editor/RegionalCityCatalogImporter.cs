#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace InfiniteCity.EditorTools
{
    public static class RegionalCityCatalogImporter
    {
        private const string JsonPath = "Assets/StreamingAssets/World/US_Northeast_30_Cities.json";
        private const string AssetPath = "Assets/Data/World/USNortheastCityCatalog.asset";

        [MenuItem("Infinite City/World/Import Northeast 30-City Catalog")]
        public static void Import()
        {
            if (!File.Exists(JsonPath))
            {
                EditorUtility.DisplayDialog("Regional city catalog", "Missing " + JsonPath, "OK");
                return;
            }

            var root = JsonUtility.FromJson<CatalogJson>(File.ReadAllText(JsonPath));
            if (root == null || root.cities == null || root.cities.Length != 30)
            {
                EditorUtility.DisplayDialog("Regional city catalog", "Catalog must contain exactly 30 city records.", "OK");
                return;
            }

            EnsureFolder("Assets/Data");
            EnsureFolder("Assets/Data/World");
            var asset = AssetDatabase.LoadAssetAtPath<InfiniteCity.World.RegionalCityCatalog>(AssetPath);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<InfiniteCity.World.RegionalCityCatalog>();
                AssetDatabase.CreateAsset(asset, AssetPath);
            }

            var serialized = new SerializedObject(asset);
            var list = serialized.FindProperty("cities");
            list.ClearArray();
            for (int i = 0; i < root.cities.Length; i++)
            {
                var source = root.cities[i];
                list.InsertArrayElementAtIndex(i);
                var item = list.GetArrayElementAtIndex(i);
                item.FindPropertyRelative("rank").intValue = source.rank;
                item.FindPropertyRelative("id").stringValue = source.id;
                item.FindPropertyRelative("cityName").stringValue = source.name;
                item.FindPropertyRelative("state").stringValue = source.state;
                item.FindPropertyRelative("latitude").doubleValue = source.lat;
                item.FindPropertyRelative("longitude").doubleValue = source.lon;
                item.FindPropertyRelative("extentKm").vector2Value = new Vector2(source.extentKm[0], source.extentKm[1]);
                item.FindPropertyRelative("districtCount").intValue = source.districts;
            }
            serialized.ApplyModifiedProperties();
            EditorUtility.SetDirty(asset);
            AssetDatabase.SaveAssets();
            Selection.activeObject = asset;
            Debug.Log("Imported " + root.cities.Length + " Northeast US city world tiles.");
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path).Replace("\\", "/");
            if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }

        [Serializable] private sealed class CatalogJson { public CityJson[] cities; }
        [Serializable] private sealed class CityJson
        {
            public int rank; public string id; public string name; public string state;
            public double lat; public double lon; public float[] extentKm; public int districts;
        }
    }
}
#endif