using UnityEngine;
namespace InfiniteCity.Ecosystem {
public enum WildlifeClass { Mammal,Bird,Fish,Reptile,Amphibian,Insect,Arachnid,Other }
public enum WildlifeOrigin { Native,Introduced,Domestic,CaptiveExotic }
public enum WildlifeDisposition { Skittish,Neutral,Territorial,Predatory,Domestic }
[CreateAssetMenu(menuName="Infinite City/Ecosystem/Wildlife Species")]
public sealed class WildlifeSpecies:ScriptableObject {
public string speciesId,commonName,scientificName;
public WildlifeClass wildlifeClass; public WildlifeOrigin origin; public WildlifeDisposition disposition;
[Min(.1f)] public float adultMassKg=1, lifespanYears=5, populationDensityPerKm2=1, homeRangeMeters=100;
public string[] habitatTags,dietTags,seasonTags;
[Min(0)] public float fleeDistance=18,perceptionRadius=30,moveSpeed=3;
public bool canBeKeptAsPet,protectedSpecies; public GameObject worldPrefab;
}}