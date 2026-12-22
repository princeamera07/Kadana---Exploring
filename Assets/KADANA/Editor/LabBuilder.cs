using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Unity.AI.Navigation;
using System.Linq;
using static Kadana.Paint;
namespace Kadana {
public static class LabBuilder {
 const string root="Assets/KADANA/",scene=root+"Scenes/ArtLab.unity";
 static readonly string[] names={"Neutral","Sunprint","Red Ink","Bit Rust","Orchid","Night Press"};
 // Concrete, road, trim, glazing, hazard, body, armor, tell, blade, wrap, blood, arc, sky, sun, ambient
 static readonly string[] palettes={
 "BFC4C8 777C83 535C64 314351 F7B843 933939 393442 FFD335 E8EEF0 403535 9C1022 6CD9E9 ADC6D4 FFF8EE 9BA3AB",
 "FFE7BA 70849B 294462 205477 FF793B D53B52 31284D FFF343 DFFFFE 213450 C61545 00FAEF 74D9F7 FFF2CE BEA3ED",
 "FFF8DF E0D8C6 222027 433C40 B82323 393031 19151D F34519 FFFBEA 201920 B30921 FF532B F5EBD4 FFF9EC CEC6BE",
 "BFA68B 645568 343252 235065 F7B750 E56A45 572750 FFF093 FFEFBD 503950 E71942 62FFBF E69982 FFBE84 9B93CE",
 "F3C3CB 7774AB 413779 37688D FFD459 0A6666 192F50 FFE15B E5FFE5 332557 D82463 5BFFE4 F7A3BF FFE3B0 BABBFF",
 "7CAABC 414369 15122D 21324B F6D550 ED4672 2A1636 FFEE5C E3FDFF 1D1232 ED175D F7D546 5874A6 FFA8BE 7977B3"};
 static T Save<T>(T obj,string path) where T:Object {
    var old=AssetDatabase.LoadAssetAtPath<T>(root+path);
    if(old)return old;
    AssetDatabase.CreateAsset(obj,root+path);return obj;
 }
 static Mesh Shape(PrimitiveType type){
    var go=GameObject.CreatePrimitive(type);var m=go.GetComponent<MeshFilter>().sharedMesh;Object.DestroyImmediate(go);return m;
 }
 static ArtStyleProfile Style(int i){
    string dir="ArtStyles/"+(i==0?"Baseline":"Style0"+i)+"/",path=dir+names[i]+".asset";
    var existing=AssetDatabase.LoadAssetAtPath<ArtStyleProfile>(root+path);if(existing)return existing;
    var p=ScriptableObject.CreateInstance<ArtStyleProfile>();
    var colors=palettes[i].Split(' ').Select(x=>{ColorUtility.TryParseHtmlString("#"+x,out var c);return c;}).ToArray();
    p.surfaces=new Material[(int)Leaf];p.filtering=i==3?FilterMode.Point:FilterMode.Bilinear;
    int res=i==3?32:128;var tex=new Texture2D(res,res,TextureFormat.RGBA32,true){filterMode=p.filtering};
    var random=new System.Random(12);
    for(int y=0;y<res;y++)for(int x=0;x<res;x++)
        tex.SetPixel(x,y,Color.white*(float)(.22+.76*random.NextDouble()));
    tex.Apply();tex=Save(tex,dir+"Grain.asset");
    p.outline=new float[]{0,.85f,1,0,0,1}[i];
    for(int j=0;j<(int)Leaf;j++){
        var mat=new Material(Shader.Find("Kadana/Print")){color=colors[j]};
        mat.SetFloat("_Mode",i);mat.SetTexture("_Paper",tex);mat.SetFloat("_Edge",p.outline);
        if(j==(int)Eye||j==(int)Flash)mat.SetFloat("_Glow",1.6f);
        p.surfaces[j]=Save(mat,dir+(Paint)j+".mat");
    }
    p.accent=colors[11];p.ink=colors[10];p.haze=colors[12];p.sun=colors[13];p.ambient=colors[14];
    p.density=new float[]{.011f,.014f,.022f,.024f,.016f,.027f}[i];
    p.power=i==5?1.05f:1.45f;p.shadows=i==0||i==4?LightShadows.Soft:LightShadows.Hard;
    var sky=new Material(Shader.Find("Skybox/Procedural"));sky.SetColor("_SkyTint",p.haze);sky.SetColor("_GroundColor",p.haze);
    sky.SetFloat("_AtmosphereThickness",i==5?.38f:.86f);p.sky=Save(sky,dir+"Atmosphere.mat");
    var trail=new Material(Shader.Find("Universal Render Pipeline/Unlit"));trail.SetColor("_BaseColor",p.accent*1.6f);p.trail=Save(trail,dir+"Cut.mat");
    p.grade=Save(ScriptableObject.CreateInstance<VolumeProfile>(),dir+"Finish.asset");
    var grade=p.grade.Add<ColorAdjustments>(true);grade.contrast.value=i==0?0:9;
    var bloom=p.grade.Add<Bloom>(true);bloom.intensity.value=i==2?0:.25f;bloom.threshold.value=1.1f;
    AssetDatabase.AddObjectToAsset(grade,p.grade);AssetDatabase.AddObjectToAsset(bloom,p.grade);EditorUtility.SetDirty(p.grade);
    p.ornament=Shape(new[]{PrimitiveType.Cube,PrimitiveType.Cylinder,PrimitiveType.Capsule,PrimitiveType.Cube,PrimitiveType.Sphere,PrimitiveType.Quad}[i]);
    p.fragment=Shape(i==2||i==0?PrimitiveType.Sphere:i==4?PrimitiveType.Capsule:PrimitiveType.Cube);
    p.scatter=i==2?.58f:i==5?1.5f:1;return Save(p,path);
 }
 static Transform parent;static ArtStyleProfile neutral;
 static GameObject Box(string name,Paint p,float x,float y,float z,float w,float h,float d,bool solid=false,float tilt=0){
    var o=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer));o.transform.SetParent(parent,false);
    o.GetComponent<MeshFilter>().sharedMesh=cube;o.GetComponent<MeshRenderer>().sharedMaterial=neutral.surfaces[(int)p];
    o.transform.localPosition=new(x,y,z);o.transform.localScale=new(w,h,d);o.transform.localRotation=Quaternion.Euler(tilt,0,0);
    if(solid)o.AddComponent<BoxCollider>();return o;
 }
 static Mesh cube;
 static void District(){
    cube=Shape(PrimitiveType.Cube);
    Box("Plaza",Asphalt,0,-.3f,9,36,.6f,68,true);
    Box("South",Cement,0,3,-24,36,6,1,true);
    Box("North",Cement,0,5,42,36,10,1,true);
    var rng=new System.Random(41);
    foreach(int s in new[]{-1,1}){
        Box("Run wall",Cement,17*s,3,9,2,6,66,true);
        Box("Street",Cement,11*s,3,-12,10,6,23,true);
        Box("Underpass",Trim,10*s,3,32,12,6,19,true);
        for(int i=0;i<9;i++){
            int z=-20+i*7;float x=(z<0?9:z>22?7:19)*s;int h=rng.Next(3,8);
            Box("Tenement",i%3==0?Trim:Cement,x,3+h*1.5f,z,6,h*3,6.93f);
            Box("Cornice",Trim,x,3+h*3,z,6.5f,.4f,7);
            for(int j=0;j<h;j++){
                Box("Ribbon window",Glass,x-s*3,4.5f+j*3,z,.12f,1.65f,6);
                Box("Ledge",Trim,x-s*3,3.65f+j*3,z,.45f,.22f,6.6f);
            }
            for(int k=0;k<3;k++)Box("Fin",Cement,x-s*3,3+h*1.5f,z-2+k*2,.32f,h*3,.26f);
            Box("Skyline",Trim,24*s,9,z,8,rng.Next(22,48),6);
            Box("Transit band",Signal,x-s*3,1.25f,z,.14f,.32f,7);
            if(i%2==0)Box("Crest",Signal,x-s*3.4f,6,z,.7f,3,1.2f);
        }
        for(int i=0;i<12;i++)Box("Lane",Steel,s*2,.008f,-22+i*5,.12f,.012f,2);
        Box("Gallery",Cement,s*12,1.5f,12,7,3,10,true);
        Box("Lip",Signal,s*12,2.85f,12,7.1f,.24f,10.1f);
        Box("Ramp",Trim,s*12,1.33f,3.5f,5,.32f,7.64f,true,-23.2f);
        for(int j=0;j<12;j++)Box("Stair",Cement,s*12,(12-j)*.125f,17.22f+j*.44f,5,(12-j)*.25f,.45f,true);
        Box("Refuge",Trim,4.5f*s,1.9f,-18,3,3.8f,.6f,true);
        Box("Beacon",Flash,3*s,1.9f,-18,.16f,3.8f,.65f);
        for(int j=0;j<8;j++)Box("Rubble",Cement,s*(4.8f+(float)rng.NextDouble()),.25f,-13+j*.83f,1,(float)rng.NextDouble()+.3f,.75f,false,j*19);
        for(int z=26;z<=38;z+=4){
            Box("Rib",Cement,3.9f*s,2,z,.35f,4,.45f,true);
            Box("Strip",Flash,s*2.9f,3.86f,z,1.5f,.13f,.23f);
        }
        Box("Divider",Trim,s*5,.58f,12,1.2f,1.16f,4,true);
        Box("Rail",Signal,s*5,1.1f,12,1.3f,.15f,4.1f);
    }
    Box("Roof",Trim,0,4.25f,33,9,.5f,18,true);
    Box("Lintel",Trim,0,4.6f,23,12,1.6f,1,true);
    Box("North sign",Signal,0,4.6f,22.45f,6,1,.1f);
    for(int i=-2;i<=2;i++)Box("Index",Trim,i,4.6f,22.36f,.34f,.6f,.1f);
    Box("Sanctuary",Trim,0,3.92f,-21,12,.3f,6,true);
    Box("Pad",Flash,0,.02f,-18,6,.02f,.14f);
    for(int i=0;i<6;i++)Box("Crossing",Cement,-3.75f+1.5f*i,.01f,-2,1,.01f,2);
    // Collapsed footbridge and a derelict van
    Box("Broken span",Trim,-5,5,-4,6,1,3,true,12);
    Box("Span stripe",Signal,-5,5,-5.54f,6,.25f,.12f);
    Box("Van",Signal,4.3f,.74f,-9,2.1f,1.3f,4.4f,true);
    Box("Cab",Glass,4.3f,1.76f,-8.6f,2,.85f,3.5f,true);
    Box("Cap",Trim,4.3f,2.2f,-8.6f,2.1f,.15f,3.6f);
    for(int i=0;i<6;i++)Box("Barricade",Signal,i%2==0?-3:3,.52f,2+i*3,1.04f,1.04f,1.04f,true);
 }
 [MenuItem("Tools/KADANA/Build Art Lab")]
 public static void Build(){
    if(System.IO.File.Exists(scene)){
        if(!EditorSceneManager.GetActiveScene().isDirty&&EditorSceneManager.GetActiveScene().path!=scene)EditorSceneManager.OpenScene(scene);
        return;
    }
    neutral=Style(0);var profiles=new[]{Style(0)};
    var previous=EditorSceneManager.GetActiveScene();
    var lab=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
    EditorSceneManager.SetActiveScene(lab);
    parent=new GameObject("Sector 07").transform;District();
    var nav=parent.gameObject.AddComponent<NavMeshSurface>();nav.collectObjects=CollectObjects.Children;
    nav.useGeometry=UnityEngine.AI.NavMeshCollectGeometry.PhysicsColliders;
    PrefabUtility.SaveAsPrefabAssetAndConnect(parent.gameObject,root+"Prefabs/Sector.prefab",InteractionMode.AutomatedAction);
    var art=parent.gameObject.AddComponent<ArtStyleManager>();art.profiles=profiles;
    var sun=new GameObject("Afternoon").AddComponent<Light>();sun.type=LightType.Directional;sun.transform.rotation=Quaternion.Euler(48,32,0);
    art.keyLight=sun;art.volume=new GameObject("Film").AddComponent<Volume>();art.volume.isGlobal=true;
    var game=new GameObject("KADANA").AddComponent<Lab>();game.art=art;game.config=Save(ScriptableObject.CreateInstance<Tuning>(),"ScriptableObjects/Balance.asset");
    var cam=new GameObject("Main Camera",typeof(AudioListener)).AddComponent<Camera>();cam.tag="MainCamera";
    cam.transform.position=new(0,1.65f,-21);cam.nearClipPlane=.035f;cam.GetUniversalAdditionalCameraData().renderPostProcessing=true;game.cam=cam;
    EditorSceneManager.SaveScene(lab,scene);AssetDatabase.SaveAssets();
    if(!previous.isDirty&&previous.path=="Assets/Scenes/SampleScene.unity")EditorSceneManager.CloseScene(previous,true);
    DualLab.Rebuild();Debug.Log("Kadana lab saved");
 }
 [MenuItem("Tools/KADANA/Record Combat Comparison")]
 public static void Reel(){
    if(EditorApplication.isPlaying||EditorSceneManager.GetActiveScene().isDirty)return;
    if(EditorSceneManager.GetActiveScene().path!=scene)Build();
    SessionState.SetBool("KadanaReel",true);EditorApplication.isPlaying=true;
 }
 [MenuItem("Tools/KADANA/Run Trial")]
 public static void Trial(){
    if(EditorApplication.isPlaying||EditorSceneManager.GetActiveScene().isDirty)return;
    Build();SessionState.SetBool("KadanaTrial",true);EditorApplication.EnterPlaymode();
 }
 [MenuItem("Tools/KADANA/Windows Build")]
 public static void Windows(){
    var report=BuildPipeline.BuildPlayer(new[]{scene},"Builds/Kadana/Kadana.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
    Debug.Log("Kadana Windows "+report.summary.result);
 }
}
}
