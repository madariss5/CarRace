#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;
using UnityEngine;
using CarXStreet.World.ScriptableObjects;

namespace CarXStreet.Editor
{
    public static class CityDistrictBuilder
    {
        const string Output = "Assets/GeneratedCity";
        [MenuItem("CarXStreet/Setup/Generate City Districts")]
        public static void Generate()
        {
            var map = AssetDatabase.LoadAssetAtPath<WorldMapDefinition>("Assets/ScriptableObjects/World/SO_WorldMap.asset");
            var streaming = AssetDatabase.LoadAssetAtPath<WorldStreamingSettings>("Assets/ScriptableObjects/World/SO_StreamingSettings.asset");
            if (map == null || streaming == null) throw new InvalidOperationException("Create Open World System first.");
            var models = AssetDatabase.FindAssets("t:Model", new[] {"Assets/Racing_Game/Models/Level_Design/Models/Buildings"})
                .Select(AssetDatabase.GUIDToAssetPath).OrderBy(p => p)
                .Select(AssetDatabase.LoadAssetAtPath<GameObject>).Where(m => m != null).ToArray();
            if (models.Length == 0) throw new InvalidOperationException("Building models unavailable; hydrate Git LFS.");
            if (!AssetDatabase.IsValidFolder(Output)) AssetDatabase.CreateFolder("Assets", "GeneratedCity");
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) throw new InvalidOperationException("URP Lit shader missing.");
            var asphalt = MaterialAsset("Asphalt", shader, new Color(.105f,.11f,.12f));
            var concrete = MaterialAsset("Concrete", shader, new Color(.45f,.45f,.43f));
            var paint = MaterialAsset("RoadPaint", shader, new Color(.88f,.86f,.75f));
            var settings = AddressableAssetSettingsDefaultObject.GetSettings(true);
            var group = settings.FindGroup("GeneratedCity") ?? settings.CreateGroup("GeneratedCity", false, false, true, null, typeof(BundledAssetGroupSchema), typeof(ContentUpdateGroupSchema));
            var schema = group.GetSchema<BundledAssetGroupSchema>();
            schema.BuildPath.SetVariableByName(settings, "Local.BuildPath");
            schema.LoadPath.SetVariableByName(settings, "Local.LoadPath");
            float size = streaming.CellSize;
            foreach (var descriptor in map.Chunks)
            {
                if (descriptor == null) continue;
                var root = new GameObject("District_" + descriptor.ChunkId);
                try
                {
                    var random = new System.Random(unchecked(descriptor.GridCoordinate.x * 73856093 ^ descriptor.GridCoordinate.y * 19349663));
                    Slab(root.transform, "Ground", Vector3.zero + Vector3.down*.6f, new Vector3(size,1,size), asphalt, true);
                    int blocks = Mathf.Max(2, Mathf.RoundToInt(size / 64f));
                    float step = size / blocks;
                    float road = Mathf.Min(14f, step*.3f);
                    for (int x=0; x<blocks; x++)
                    for (int z=0; z<blocks; z++)
                    {
                        float px = -size*.5f + (x+.5f)*step;
                        float pz = -size*.5f + (z+.5f)*step;
                        float width = step-road;
                        Slab(root.transform,"Sidewalk",new Vector3(px,.02f,pz),new Vector3(width,.24f,width),concrete,true);
                        if ((x+z)%5 != 0)
                        {
                            var model = (GameObject)PrefabUtility.InstantiatePrefab(models[random.Next(models.Length)]);
                            model.transform.SetParent(root.transform,false);
                            model.transform.localRotation = Quaternion.Euler(0,90*random.Next(4),0);
                            var renderers = model.GetComponentsInChildren<Renderer>();
                            if (renderers.Length == 0) { UnityEngine.Object.DestroyImmediate(model); continue; }
                            Bounds bounds = renderers[0].bounds;
                            foreach(var renderer in renderers) bounds.Encapsulate(renderer.bounds);
                            float scale = Mathf.Min(1f,(width-4f)/Mathf.Max(.01f,Mathf.Max(bounds.size.x,bounds.size.z)));
                            model.transform.localScale *= scale;
                            bounds = renderers[0].bounds;
                            foreach(var renderer in renderers) bounds.Encapsulate(renderer.bounds);
                            model.transform.position += new Vector3(px-bounds.center.x,.15f-bounds.min.y,pz-bounds.center.z);
                            var collider = model.AddComponent<BoxCollider>();
                            collider.center = model.transform.InverseTransformPoint(bounds.center + new Vector3(px-bounds.center.x,.15f-bounds.min.y,pz-bounds.center.z));
                            var localSize = model.transform.InverseTransformVector(bounds.size);
                            collider.size = new Vector3(Mathf.Abs(localSize.x),Mathf.Abs(localSize.y),Mathf.Abs(localSize.z));
                            foreach(var tr in model.GetComponentsInChildren<Transform>()) tr.gameObject.isStatic = true;
                        }
                        float lineX = px-step*.5f;
                        float lineZ = pz-step*.5f;
                        for(float d=road;d<step-road;d+=8f)
                        {
                            Slab(root.transform,"LaneMark",new Vector3(lineX,-.085f,lineZ+d),new Vector3(.15f,.03f,3f),paint,false);
                            Slab(root.transform,"LaneMark",new Vector3(lineX+d,-.085f,lineZ),new Vector3(3f,.03f,.15f),paint,false);
                        }
                    }
                    var path = Output + "/" + descriptor.ChunkId + ".prefab";
                    PrefabUtility.SaveAsPrefabAsset(root,path);
                    var entry = settings.CreateOrMoveEntry(AssetDatabase.AssetPathToGUID(path),group);
                    entry.address = descriptor.AddressableKey;
                }
                finally { UnityEngine.Object.DestroyImmediate(root); }
            }
            EditorUtility.SetDirty(settings);
            AssetDatabase.SaveAssets();
            Debug.Log("Generated local city district prefabs. Build Addressables before APK.");
        }
        static Material MaterialAsset(string name, Shader shader, Color color)
        {
            string path = Output+"/"+name+".mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if(mat != null) return mat;
            mat = new Material(shader); mat.color=color;
            AssetDatabase.CreateAsset(mat,path);
            return mat;
        }
        static void Slab(Transform parent,string name,Vector3 position,Vector3 size,Material material,bool collision)
        {
            var obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obj.name=name; obj.transform.SetParent(parent,false);
            obj.transform.localPosition=position; obj.transform.localScale=size;
            obj.GetComponent<Renderer>().sharedMaterial=material;
            if(!collision) UnityEngine.Object.DestroyImmediate(obj.GetComponent<Collider>());
            obj.isStatic=true;
        }
    }
}
#endif
