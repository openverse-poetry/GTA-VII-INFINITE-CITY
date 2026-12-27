using System; using UnityEngine;
namespace InfiniteCity.Ecosystem {
public enum WildlifeOffence { None,ProtectedSpeciesHarm,OutOfSeasonHarvest,RestrictedZoneHarvest,OverLimitHarvest,UnlicensedHarvest }
[Serializable] public struct WildlifeLawResult { public WildlifeOffence offence; public int fine; public int wantedLevelDelta; public bool confiscate; public string message; }
public sealed class WildlifeLawService:MonoBehaviour {
 [SerializeField] int protectedSpeciesFine=2500,restrictedZoneFine=900,outOfSeasonFine=600,overLimitFine=400;
 [SerializeField] string[] restrictedZoneIds=new string[0];
 public WildlifeLawResult Evaluate(WildlifeSpecies species,string zoneId,bool inSeason,bool licensed,int harvestedThisPeriod,int legalLimit) {
  if(!species)return Result(WildlifeOffence.None,0,0,false,"No species data.");
  if(species.protectedSpecies)return Result(WildlifeOffence.ProtectedSpeciesHarm,protectedSpeciesFine,2,true,"Protected wildlife violation.");
  if(Array.IndexOf(restrictedZoneIds,zoneId)>=0)return Result(WildlifeOffence.RestrictedZoneHarvest,restrictedZoneFine,1,true,"Restricted habitat violation.");
  if(!inSeason)return Result(WildlifeOffence.OutOfSeasonHarvest,outOfSeasonFine,1,true,"Closed season violation.");
  if(!licensed)return Result(WildlifeOffence.UnlicensedHarvest,outOfSeasonFine,1,true,"Missing permit.");
  if(harvestedThisPeriod>=legalLimit)return Result(WildlifeOffence.OverLimitHarvest,overLimitFine,1,true,"Daily quota exceeded.");
  return Result(WildlifeOffence.None,0,0,false,"No offence recorded.");
 }
 static WildlifeLawResult Result(WildlifeOffence o,int fine,int wanted,bool confiscate,string message)=>new WildlifeLawResult{offence=o,fine=fine,wantedLevelDelta=wanted,confiscate=confiscate,message=message};
}
}