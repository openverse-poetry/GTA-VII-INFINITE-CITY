using UnityEngine;
namespace InfiniteCity.World {
public static class WorldTextureBudgetEstimator {
 public static long EstimateBytes(int width,int height,int bytesPerPixel,bool mipmaps) {
  if(width<1||height<1||bytesPerPixel<1)return 0;
  long pixels=0;int w=width,h=height;
  while(true){pixels+=(long)w*h;if(!mipmaps||(w==1&&h==1))break;w=Mathf.Max(1,w/2);h=Mathf.Max(1,h/2);}
  return pixels*bytesPerPixel;
 }
 public static long EstimateRgba32Bytes(int width,int height,bool mipmaps=true)=>EstimateBytes(width,height,4,mipmaps);
 public static long EstimateCompressedBytes(int width,int height,int bitsPerPixel,bool mipmaps=true) { if(bitsPerPixel<1)return 0;return EstimateBytes(width,height,bitsPerPixel,mipmaps)/8; }
 public static int SelectTextureTier(float distance,WorldContentBudget budget) {
  if(budget==null)return 1024;
  if(distance<=budget.fullDetailRadius)return budget.maximumHeroTextureSize;
  if(distance<=budget.mediumDetailRadius)return budget.maximumStandardTextureSize;
  return budget.maximumDistantTextureSize;
 }
}
}