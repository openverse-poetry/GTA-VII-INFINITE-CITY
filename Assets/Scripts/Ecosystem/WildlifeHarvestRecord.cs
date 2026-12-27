using System;
namespace InfiniteCity.Ecosystem {
[Serializable] public sealed class WildlifeHarvestRecord {
 public string speciesId,zoneId,utcTimestamp,playerId;
 public int quantity;
 public bool inSeason,licensed;
 public WildlifeOffence offence;
 public int fine;
}
}