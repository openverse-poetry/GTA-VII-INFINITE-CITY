#!/usr/bin/env python3
"""Generate the expanded GTA VII content pack (procedural original assets).
Run from the Unity project root: python Tools/generate_expanded_content.py --output GeneratedContent
Requires: pillow, numpy
"""
import argparse, json, math
from pathlib import Path
import numpy as np
from PIL import Image

def main():
    ap=argparse.ArgumentParser()
    ap.add_argument("--output",default="GeneratedContent")
    ap.add_argument("--seed",type=int,default=7717)
    a=ap.parse_args()
    root=Path(a.output); rng=np.random.default_rng(a.seed)
    folders=["Textures","Normals","Props","Items","Missions","Sectors","AudioEvents","Districts"]
    for f in folders:(root/f).mkdir(parents=True,exist_ok=True)
    names=["Asphalt","Concrete","Brick","Glass","Metal","Sand","Grass","Road","Roof","Leather"]
    for i in range(200):
        h=rng.normal(110+(i%7)*10,22,(512,512)).clip(0,255).astype(np.uint8)
        rgb=np.stack([h,np.roll(h,i%11,0),np.roll(h,i%17,1)],2)
        Image.fromarray(rgb).save(root/"Textures"/f"T_{names[i%10]}_{i:03}.png",optimize=True)
        gy,gx=np.gradient(h.astype(np.float32)/255); nx=-gx*9; ny=-gy*9; nz=np.ones_like(nx)
        m=np.sqrt(nx*nx+ny*ny+nz*nz)
        normal=np.stack(((nx/m*.5+.5)*255,(ny/m*.5+.5)*255,(nz/m*.5+.5)*255),2).astype(np.uint8)
        Image.fromarray(normal).save(root/"Normals"/f"N_{names[i%10]}_{i:03}.png",optimize=True)
    for i in range(500):
        w=.4+(i%17)*.13; h=.5+(i%29)*.19; d=.4+(i%23)*.11
        v=[(-w,0,-d),(w,0,-d),(w,0,d),(-w,0,d),(-w,h,-d),(w,h,-d),(w,h,d),(-w,h,d)]
        f=[(1,2,6,5),(2,3,7,6),(3,4,8,7),(4,1,5,8),(5,6,7,8),(1,4,3,2)]
        lines=[f"o UrbanProp_{i:04}"]+[f"v {x} {y} {z}" for x,y,z in v]+["f "+" ".join(map(str,x)) for x in f]
        (root/"Props"/f"UrbanProp_{i:04}.obj").write_text("\n".join(lines)+"\n")
        kind=["vehicle","weapon","collectible","shop_item","world_prop"][i%5]
        obj={"id":f"{kind}_{i:04}","type":kind,"tier":1+i%5,"value":25*(1+i%40),"district":i%25}
        (root/"Items"/f"{kind}_{i:04}.json").write_text(json.dumps(obj,indent=2))
        mission={"missionId":f"sidejob_{i:04}","title":f"City Contract {i+1}","district":i%25,"difficulty":1+i%5,"reward":500+100*(i%20)}
        (root/"Missions"/f"SideJob_{i:04}.json").write_text(json.dumps(mission,indent=2))
        x=i%25-12; z=i//25-10
        sector={"id":f"sector_{i:03}","coordinates":[x,z],"bounds":[x*256,z*256,(x+1)*256,(z+1)*256],"district":i%25}
        (root/"Sectors"/f"Sector_{i:03}.json").write_text(json.dumps(sector,indent=2))
        event={"event":f"audio_{i:04}","category":["vehicle","combat","ambience","ui","mission"][i%5],"clip":["Engine_Idle","Engine_Rev","Tire_Screech","Pistol_Shot","Explosion"][i%5]+".wav"}
        (root/"AudioEvents"/f"AudioEvent_{i:04}.json").write_text(json.dumps(event,indent=2))
        district={"id":f"district_{i:03}","name":f"Urban Zone {i+1}","security":1+i%5,"seed":a.seed+i}
        (root/"Districts"/f"District_{i:03}.json").write_text(json.dumps(district,indent=2))
    print("Generated",sum(1 for p in root.rglob("*") if p.is_file()),"files in",root)
if __name__=="__main__":main()
