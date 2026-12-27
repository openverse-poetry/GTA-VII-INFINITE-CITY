#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using InfiniteCity.Player;
using InfiniteCity.Core;
using InfiniteCity.Police;
using InfiniteCity.World;
using GTA7.Economy;
using GTA7.UI;

namespace InfiniteCity.EditorTools
{
    /// <summary>Creates a deterministic, playable greybox city scene using only Unity primitives.</summary>
    public static class CityPrototypeBuilder
    {
        private const string ScenePath="Assets/Scenes/InfiniteCityPrototype.unity";
        [MenuItem("GTA VII/Build Playable City Prototype")]
        public static void Build()
        {
            if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EnsureFolder("Assets/Scenes");
            Scene scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            CreateLighting();
            CreateRoadNetwork();
            CreateDistrict();
            GameObject player=CreatePlayer();
            CreateServices(player.transform);
            CreateCamera(player.transform);
            CreatePickups();
            EditorSceneManager.SaveScene(scene,ScenePath);
            AssetDatabase.SaveAssets();
            EditorUtility.DisplayDialog("GTA VII Prototype","Playable greybox scene created. Open InfiniteCityPrototype and press Play.","OK");
        }
        private static void EnsureFolder(string path)
        {
            if(AssetDatabase.IsValidFolder(path)) return;
            string parent=System.IO.Path.GetDirectoryName(path).Replace("\\","/");
            string name=System.IO.Path.GetFileName(path);
            if(!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent,name);
        }
        private static void CreateLighting()
        {
            var light=new GameObject("Sun",typeof(Light));
            var l=light.GetComponent<Light>(); l.type=LightType.Directional; l.intensity=1.15f;
            light.transform.rotation=Quaternion.Euler(48,-32,0);
            RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight=new Color(.42f,.46f,.52f);
            RenderSettings.fog=true; RenderSettings.fogColor=new Color(.56f,.62f,.68f); RenderSettings.fogDensity=.0025f;
        }
        private static void CreateRoadNetwork()
        {
            Make("City Ground",PrimitiveType.Plane,new Vector3(0,-.12f,0),new Vector3(18,1,18),new Color(.19f,.24f,.2f));
            for(int i=-3;i<=3;i++)
            {
                Make("Road North South",PrimitiveType.Cube,new Vector3(i*24,.015f,0),new Vector3(8,.08f,170),new Color(.12f,.13f,.15f));
                Make("Road East West",PrimitiveType.Cube,new Vector3(0,.02f,i*24),new Vector3(170,.08f,8),new Color(.12f,.13f,.15f));
                Make("Road Marking",PrimitiveType.Cube,new Vector3(i*24,.07f,0),new Vector3(.16f,.02f,165),new Color(.85f,.75f,.36f));
            }
        }
        private static void CreateDistrict()
        {
            var rng=new System.Random(7127);
            for(int x=-3;x<=3;x++) for(int z=-3;z<=3;z++)
            {
                if(Mathf.Abs(x)%1==0 && Mathf.Abs(z)%1==0 && (x==0 || z==0)) continue;
                float cx=x*24+12,cz=z*24+12;
                for(int n=0;n<3;n++)
                {
                    float w=RandomRange(rng,5,10),d=RandomRange(rng,5,10),h=RandomRange(rng,8,38);
                    float px=cx+RandomRange(rng,-8,8),pz=cz+RandomRange(rng,-8,8);
                    var building=Make("Building Block",PrimitiveType.Cube,new Vector3(px,h/2,pz),new Vector3(w,h,d),new Color(.28f,.32f,.38f));
                    building.transform.rotation=Quaternion.Euler(0,RandomRange(rng,-8,8),0);
                    Make("Roof Unit",PrimitiveType.Cube,new Vector3(px,h+.6f,pz),new Vector3(w*.45f,1.2f,d*.45f),new Color(.17f,.19f,.22f));
                }
            }
        }
        private static GameObject CreatePlayer()
        {
            var go=new GameObject("Player",typeof(CharacterController),typeof(ThirdPersonMotor),typeof(Wallet),typeof(RuntimeHUD));
            go.tag="Player"; go.transform.position=new Vector3(3,1,3);
            var controller=go.GetComponent<CharacterController>(); controller.height=1.8f; controller.radius=.38f; controller.center=new Vector3(0,.9f,0);
            var body=Make("Player Visual",PrimitiveType.Capsule,new Vector3(0,0,0),Vector3.one,new Color(.18f,.55f,.9f));
            body.transform.SetParent(go.transform,false); body.transform.localPosition=new Vector3(0,0,0);\n            Object.DestroyImmediate(body.GetComponent<Collider>());
            return go;
        }
        private static void CreateServices(Transform player)
        {
            var session=new GameObject("Game Session",typeof(GameSession));
            var police=new GameObject("Wanted Director",typeof(WantedDirector));
            var pickupRoot=new GameObject("City Collectibles");
            for(int i=0;i<5;i++)
            {
                var p=Make("Crime Scene Prop",PrimitiveType.Cube,new Vector3(14+i*4,.5f,12),new Vector3(1,1,1),new Color(.7f,.24f,.16f));
                p.AddComponent<BoxCollider>().isTrigger=true;
            }
        }
        private static void CreateCamera(Transform target)
        {
            var cameraObject=new GameObject("Main Camera",typeof(Camera),typeof(AudioListener),typeof(ThirdPersonCamera));
            cameraObject.tag="MainCamera";
            cameraObject.transform.position=target.position+new Vector3(0,3,-6);
            cameraObject.GetComponent<ThirdPersonCamera>().SetTarget(target);\n            var motor=target.GetComponent<ThirdPersonMotor>();\n            if(motor!=null) motor.SetCamera(cameraObject.transform);
        }
        private static void CreatePickups()
        {
            for(int i=0;i<18;i++)
            {
                float angle=i*Mathf.PI*2/18;
                var go=Make("Cash Pickup",PrimitiveType.Sphere,new Vector3(Mathf.Cos(angle)*34,.8f,Mathf.Sin(angle)*34),Vector3.one*.7f,new Color(.95f,.72f,.12f));
                var collider=go.GetComponent<SphereCollider>(); collider.isTrigger=true;
                go.AddComponent<CollectiblePickup>();
            }
        }
        private static GameObject Make(string name,PrimitiveType type,Vector3 position,Vector3 scale,Color color)
        {
            var go=GameObject.CreatePrimitive(type); go.name=name; go.transform.position=position; go.transform.localScale=scale;
            var renderer=go.GetComponent<Renderer>(); renderer.sharedMaterial=new Material(Shader.Find("Standard")) { color=color };
            return go;
        }
        private static float RandomRange(System.Random rng,float min,float max)=>(float)(min+rng.NextDouble()*(max-min));
    }
}
#endif