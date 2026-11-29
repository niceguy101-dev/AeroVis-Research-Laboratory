using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using AeroVis;

namespace AeroVisEditor
{
    public static class AeroVisGalleryBuilder
    {
        const string Root = "Assets/AeroVis";
        const string Generated = Root + "/Generated";

        [MenuItem("AeroVis/Build cinematic artwork gallery")]
        public static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (!AssetDatabase.IsValidFolder(Root)) AssetDatabase.CreateFolder("Assets", "AeroVis");
            if (!AssetDatabase.IsValidFolder(Generated)) AssetDatabase.CreateFolder(Root, "Generated");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var black = Mat("Obsidian", new Color(.055f,.065f,.08f),.35f,.62f);
            var graphite = Mat("Graphite",new Color(.13f,.16f,.20f),.55f,.72f);
            var silver = Mat("Silver",new Color(.46f,.52f,.59f),.72f,.65f);
            var blue = Mat("Cyan glass",new Color(.025f,.29f,.45f),.35f,.88f);
            var floor = Mat("Studio floor",new Color(.035f,.045f,.06f),.15f,.75f);
            var ceramic = Mat("Ivory ceramic",new Color(.74f,.78f,.83f),.1f,.42f);
            var amber = Mat("Amber light sculpture",new Color(1f,.23f,.035f),0f,.25f);

            var stage = Group("Art exhibition stage");
            Shape(stage,"Studio floor",PrimitiveType.Cube,new Vector3(0,-.55f,0),new Vector3(30,1,30),floor);
            Shape(stage,"Display plinth",PrimitiveType.Cylinder,new Vector3(0,.08f,0),new Vector3(3.6f,.15f,3.6f),graphite);
            Shape(stage,"Silver plinth ring",PrimitiveType.Cylinder,new Vector3(0,.26f,0),new Vector3(3.45f,.025f,3.45f),silver);
            for (int i=0;i<12;i++)
            {
                float a = i * Mathf.PI/6f;
                Shape(stage,"Gallery accent",PrimitiveType.Cube,new Vector3(Mathf.Sin(a)*2.5f,.045f,Mathf.Cos(a)*2.5f),new Vector3(.16f,.04f,.16f),blue);
            }

            Transform[] exhibits = new Transform[4];
            // These are original abstract display sculptures, not functional vehicle models.
            exhibits[0] = Sculpture("Wraith", black, graphite, silver, blue, 0);
            exhibits[1] = Sculpture("Obsidian", black, graphite, silver, blue, 1);
            exhibits[2] = Sculpture("Viper", black, graphite, silver, blue, 2);
            exhibits[3] = Sculpture("Specter", black, graphite, silver, blue, 3);
            for(int i=1;i<exhibits.Length;i++) exhibits[i].gameObject.SetActive(false);

            // Separate civilian spaceflight stage vignette. No connection to exhibits.
            Transform vignette = Group("Civilian space-launch art vignette");
            Transform capsule = Group("Fictional civilian capsule",vignette);
            capsule.localPosition = new Vector3(0,1.1f,0);
            Shape(capsule,"Ceramic cabin",PrimitiveType.Capsule,Vector3.zero,new Vector3(.85f,1.35f,.85f),ceramic);
            Shape(capsule,"Observation band",PrimitiveType.Cylinder,new Vector3(0,.27f,0),new Vector3(.87f,.10f,.87f),blue);
            Shape(capsule,"Decorative base ring",PrimitiveType.Cylinder,new Vector3(0,-.65f,0),new Vector3(.84f,.075f,.84f),graphite);
            Transform glow = Shape(vignette,"Stage glow",PrimitiveType.Sphere,new Vector3(0,.48f,0),Vector3.one*.25f,amber);
            Light glowLight = Lamp("Amber stage lamp",LightType.Point,new Vector3(0,.55f,0),Vector3.zero,new Color(1f,.32f,.07f),0f,8f);
            glowLight.transform.SetParent(vignette,true);
            vignette.gameObject.SetActive(false);

            Lamp("Studio key",LightType.Directional,new Vector3(0,6,-3),new Vector3(40,-30,0),new Color(.85f,.93f,1f),3f,20f);
            Lamp("Studio fill",LightType.Point,new Vector3(4,3,-2),Vector3.zero,new Color(.28f,.65f,1f),800f,15f);
            Lamp("Studio rim",LightType.Point,new Vector3(-3,4,3),Vector3.zero,new Color(1f,.72f,.43f),1000f,15f);
            var camera = new GameObject("Exhibition camera").AddComponent<Camera>();
            camera.tag = "MainCamera";
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(.025f,.035f,.06f);
            camera.fieldOfView = 45f;
            camera.transform.position = new Vector3(4,3,-6);
            camera.transform.LookAt(new Vector3(0,.8f,0));
            camera.gameObject.AddComponent<AudioListener>();

            var controller = new GameObject("AeroVis presentation").AddComponent<AeroVisGallery>();
            controller.exhibits = exhibits;
            controller.cameraRig = camera.transform;
            controller.civilianVignette = vignette;
            controller.civilianCapsule = capsule;
            controller.glow = glow;
            controller.glowLight = glowLight;

            string path = AssetDatabase.GenerateUniqueAssetPath(Generated + "/AeroVis_Gallery.unity");
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene,path);
            AssetDatabase.SaveAssets();
            Selection.activeGameObject = controller.gameObject;
            EditorUtility.DisplayDialog("AeroVis","Gallery scene saved. Press Play to view the art library. Your original scene is unchanged.","OK");
        }

        static Transform Sculpture(string name,Material black,Material graphite,Material silver,Material blue,int variant)
        {
            Transform root = Group(name+" / static artwork");
            // Layered decorative shapes on a display stand; arbitrary art proportions.
            Vector3[] scales = {new Vector3(1.5f,.65f,2.25f),new Vector3(2f,.8f,1.6f),new Vector3(.85f,1.45f,.85f),new Vector3(1.25f,1.05f,1.25f)};
            var core = Shape(root,"Decorative core",variant==1 ? PrimitiveType.Cube : PrimitiveType.Sphere,new Vector3(0,.83f,0),scales[variant],black);
            if(variant==1) core.localRotation = Quaternion.Euler(0,45,0);
            for(int i=0;i<8;i++)
            {
                float a=i*Mathf.PI/4f;
                var tile=Shape(root,"Graphite decorative tile",PrimitiveType.Cube,new Vector3(Mathf.Sin(a)*.55f,1.2f,Mathf.Cos(a)*.55f),new Vector3(.24f,.045f,.24f),i%2==0?graphite:silver);
                tile.localRotation=Quaternion.Euler(0,i*45,0);
            }
            Shape(root,"Cyan exhibit accent",PrimitiveType.Sphere,new Vector3(0,1.29f,0),new Vector3(.25f,.12f,.25f),blue);
            return root;
        }

        static Transform Group(string name,Transform parent=null)
        {
            var t=new GameObject(name).transform;
            if(parent) t.SetParent(parent,false);
            return t;
        }

        static Transform Shape(Transform parent,string name,PrimitiveType primitive,Vector3 position,Vector3 scale,Material mat)
        {
            var obj=GameObject.CreatePrimitive(primitive);
            obj.name=name;
            obj.transform.SetParent(parent,false);
            obj.transform.localPosition=position;
            obj.transform.localScale=scale;
            obj.GetComponent<Renderer>().sharedMaterial=mat;
            var collider=obj.GetComponent<Collider>();
            if(collider) Object.DestroyImmediate(collider);
            return obj.transform;
        }

        static Light Lamp(string name,LightType type,Vector3 position,Vector3 rotation,Color color,float intensity,float range)
        {
            var light=new GameObject(name).AddComponent<Light>();
            light.type=type; light.color=color; light.intensity=intensity; light.range=range;
            light.transform.position=position; light.transform.rotation=Quaternion.Euler(rotation);
            return light;
        }

        static Material Mat(string name,Color color,float metallic,float smoothness)
        {
            string path=Generated+"/"+name+".mat";
            var existing=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(existing) return existing;
            Shader shader=Shader.Find("HDRP/Lit");
            if(!shader) shader=Shader.Find("Universal Render Pipeline/Lit");
            if(!shader) shader=Shader.Find("Standard");
            var mat=new Material(shader){name=name};
            if(mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor",color);
            if(mat.HasProperty("_Color")) mat.SetColor("_Color",color);
            if(mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic",metallic);
            if(mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness",smoothness);
            if(mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness",smoothness);
            AssetDatabase.CreateAsset(mat,path);
            return mat;
        }
    }
}
