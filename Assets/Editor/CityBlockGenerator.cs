using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using InfiniteCity.World;

namespace InfiniteCity.EditorTools
{
    public static class CityBlockGenerator
    {
        private const string RootName = "GENERATED_CITY";
        private static readonly Color Asphalt = new Color(0.12f, 0.13f, 0.14f);
        private static readonly Color Concrete = new Color(0.48f, 0.48f, 0.45f);
        private static readonly Color Grass = new Color(0.19f, 0.31f, 0.18f);

        [MenuItem("Infinite City/World/Generate City From Profile")]
        public static void GenerateFromProfile()
        {
            var profile = Selection.activeObject as CityLayoutProfile;
            if (profile == null)
            {
                EditorUtility.DisplayDialog("City generator", "Select a CityLayoutProfile asset first.", "OK");
                return;
            }

            profile.ValidateValues();
            if (!EditorUtility.DisplayDialog("Generate city",
                "Create " + profile.blocksX + " x " + profile.blocksZ +
                " blocks using seed " + profile.seed + "? Existing " + RootName + " will be replaced.", "Generate", "Cancel"))
                return;

            Generate(profile);
        }

        public static void Generate(CityLayoutProfile profile)
        {
            if (profile == null) throw new ArgumentNullException(nameof(profile));
            profile.ValidateValues();

            var old = GameObject.Find(RootName);
            if (old != null) Undo.DestroyObjectImmediate(old);

            var root = new GameObject(RootName);
            Undo.RegisterCreatedObjectUndo(root, "Generate city");
            var roads = CreateGroup(root.transform, "Road network");
            var blocks = CreateGroup(root.transform, "City blocks");
            var furniture = CreateGroup(root.transform, "Street furniture");
            var random = new System.Random(profile.seed);

            float pitch = profile.blockSize + profile.roadWidth;
            float totalX = profile.blocksX * pitch + profile.roadWidth;
            float totalZ = profile.blocksZ * pitch + profile.roadWidth;
            Vector3 origin = new Vector3(-totalX * 0.5f, 0f, -totalZ * 0.5f);

            CreateCube(roads, "Road surface", new Vector3(0f, -0.08f, 0f),
                new Vector3(totalX, 0.16f, totalZ), Asphalt);

            for (int x = 0; x <= profile.blocksX; x++)
            {
                float px = origin.x + profile.roadWidth * 0.5f + x * pitch;
                CreateCube(roads, "Road X " + x, new Vector3(px, 0.01f, 0f),
                    new Vector3(profile.roadWidth, 0.12f, totalZ), Asphalt);
            }
            for (int z = 0; z <= profile.blocksZ; z++)
            {
                float pz = origin.z + profile.roadWidth * 0.5f + z * pitch;
                CreateCube(roads, "Road Z " + z, new Vector3(0f, 0.02f, pz),
                    new Vector3(totalX, 0.12f, profile.roadWidth), Asphalt);
            }

            int buildingCount = 0;
            for (int x = 0; x < profile.blocksX; x++)
            for (int z = 0; z < profile.blocksZ; z++)
            {
                var block = CreateGroup(blocks, "Block_" + x.ToString("00") + "_" + z.ToString("00"));
                float minX = origin.x + profile.roadWidth + x * pitch;
                float minZ = origin.z + profile.roadWidth + z * pitch;
                float usable = profile.blockSize - profile.sidewalkWidth * 2f;

                CreateCube(block, "Sidewalk", new Vector3(minX + profile.blockSize * 0.5f, 0.12f,
                    minZ + profile.blockSize * 0.5f),
                    new Vector3(profile.blockSize, 0.24f, profile.blockSize), Concrete);

                int count = random.Next(profile.minBuildingsPerBlock, profile.maxBuildingsPerBlock + 1);
                for (int i = 0; i < count; i++)
                {
                    float w = Mathf.Min((float)(profile.minFootprint + random.NextDouble() *
                        (profile.maxFootprint - profile.minFootprint)), usable * 0.42f);
                    float d = Mathf.Min((float)(profile.minFootprint + random.NextDouble() *
                        (profile.maxFootprint - profile.minFootprint)), usable * 0.42f);
                    float h = (float)(profile.minBuildingHeight + random.NextDouble() *
                        (profile.maxBuildingHeight - profile.minBuildingHeight));
                    float px = minX + profile.sidewalkWidth + (float)random.NextDouble() * (usable - w);
                    float pz = minZ + profile.sidewalkWidth + (float)random.NextDouble() * (usable - d);
                    var color = BuildingColor(random);
                    CreateCube(block, "Building_" + i.ToString("00"),
                        new Vector3(px + w * 0.5f, h * 0.5f + 0.25f, pz + d * 0.5f),
                        new Vector3(w, h, d), color);
                    buildingCount++;
                }

                if (profile.createStreetLights)
                    CreateBlockLights(furniture, minX, minZ, profile, random);
            }

            EditorSceneManager.MarkSceneDirty(root.scene);
            Selection.activeGameObject = root;
            Debug.Log("Infinite City: generated " + (profile.blocksX * profile.blocksZ) +
                " blocks and " + buildingCount + " building masses. Seed: " + profile.seed);
        }

        private static void CreateBlockLights(Transform parent, float minX, float minZ,
            CityLayoutProfile p, System.Random random)
        {
            float end = p.blockSize;
            for (float x = 8f; x < end; x += p.streetLightSpacing)
            {
                CreateLight(parent, new Vector3(minX + x, 3f, minZ + 1.5f));
                CreateLight(parent, new Vector3(minX + x, 3f, minZ + end - 1.5f));
            }
            for (float z = 8f; z < end; z += p.streetLightSpacing)
            {
                CreateLight(parent, new Vector3(minX + 1.5f, 3f, minZ + z));
                CreateLight(parent, new Vector3(minX + end - 1.5f, 3f, minZ + z));
            }
        }

        private static void CreateLight(Transform parent, Vector3 position)
        {
            var pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pole.name = "Street light pole";
            pole.transform.SetParent(parent, true);
            pole.transform.position = position;
            pole.transform.localScale = new Vector3(0.12f, 3f, 0.12f);
            pole.GetComponent<Renderer>().sharedMaterial = MaterialFor(Color.gray);
        }

        private static Color BuildingColor(System.Random r)
        {
            float shade = 0.35f + (float)r.NextDouble() * 0.35f;
            float tint = (float)r.NextDouble() * 0.12f;
            return new Color(shade + tint, shade, shade - tint * 0.5f);
        }

        private static GameObject CreateGroup(Transform parent, string name)
        {
            var group = new GameObject(name);
            group.transform.SetParent(parent, false);
            return group;
        }

        private static void CreateCube(Transform parent, string name, Vector3 position, Vector3 scale, Color color)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, true);
            go.transform.position = position;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = MaterialFor(color);
        }

        private static Material MaterialFor(Color color)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            var material = new Material(shader) { color = color, name = "Generated_" + ColorUtility.ToHtmlStringRGB(color) };
            return material;
        }
    }
}
