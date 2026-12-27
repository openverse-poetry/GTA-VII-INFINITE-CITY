using UnityEngine;
namespace InfiniteCity.Ecosystem {
[System.Serializable] public sealed class WildlifePhotoReference {
 public string assetId,speciesId,photographer,license,sourcePage,localAssetPath,attribution;
 public bool commercialUseAllowed,derivativesAllowed,verified;
}
[CreateAssetMenu(menuName="Infinite City/Ecosystem/Wildlife Photo Reference")]
public sealed class WildlifeObservationRecord:ScriptableObject {
 public string observationId,speciesId,region,county,habitat,season,observedAtUtc;
 public double latitude,longitude;
 public string sourceDataset,sourceRecordId,sourceLicense;
 public WildlifePhotoReference[] photos;
 [TextArea] public string verificationNotes;
}
}