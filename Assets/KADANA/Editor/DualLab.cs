using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System.Linq;
namespace Kadana {
public static class DualLab {
 const string root="Assets/KADANA/ArtStyles/";
 static T Asset<T>(string path,T candidate) where T:Object{
    var existing=AssetDatabase.LoadAssetAtPath<T>(path);
    if(existing){Object.DestroyImmediate(candidate);return existing;}
    AssetDatabase.CreateAsset(candidate,path);return candidate;
 }
 static ArtStyleProfile CreateStyle(int index,ArtStyleProfile original){
    string name=index==0?"Sumi":"Voltage",dir=root+name+"/";
    if(!AssetDatabase.IsValidFolder(dir.TrimEnd('/')))AssetDatabase.CreateFolder(root.TrimEnd('/'),name);
    bool ink=index==0;
    var p=Asset(dir+name+".asset",ScriptableObject.CreateInstance<ArtStyleProfile>());
    Color[] colors=(ink?
    "FDEDC8 EBDAB5 333131 5B807D CB3724 B52D1F 282638 FFC44D FFF4CC 211E24 A31A12 F3B337 57795A 362729 CE321C":
    "FFEFCE 6581BE 19204B 1A56D8 FFBE10 F62B38 25194C FFF729 F5FAFF 181735 F3173D 05E8FF 02C9A6 312552 F22253").Split(' ').Select(x=>{ColorUtility.TryParseHtmlString("#"+x,out var c);return c;}).ToArray();
    var paper=Asset(dir+"Fibre.asset",new Texture2D(512,512,TextureFormat.RGBA32,true,true));
    var random=new System.Random(15);
    float Noise(float x,float y){
        float dx=Mathf.Floor(x),dy=Mathf.Floor(y);x-=dx;y-=dy;
        return Mathf.Lerp(Mathf.Lerp(Mathf.PerlinNoise(10*x,10*y),Mathf.PerlinNoise(10*x-10,10*y),x),
          Mathf.Lerp(Mathf.PerlinNoise(10*x,10*y-10),Mathf.PerlinNoise(10*x-10,10*y-10),x),y);
    }
    for(int y=0;y<512;y++)for(int x=0;x<512;x++){
        float u=x/512f,v=y/512f,h=Noise(u,v),n=(float)random.NextDouble();
        paper.SetPixel(x,y,new Color((h*.72f+Noise(u*4,v*4)*.28f-.5f)*1.56f+.5f,n,
        Noise(u*2,v*16)*.54f+Noise(u*3,v*40)*.28f+n*.18f,1));
    }
    paper.Apply();EditorUtility.SetDirty(paper);
    Material Mat(string shader,string label){
        var m=Asset(dir+label+".mat",new Material(Shader.Find("Kadana/"+shader)));
        m.SetTexture("_Paper",paper);if(m.HasProperty("_Comic"))m.SetFloat("_Comic",index);
        EditorUtility.SetDirty(m);return m;
    }
    p.surfaces=new Material[colors.Length];
    for(int i=0;i<colors.Length;i++){
        Material m=Mat(ink?"Wash":"Panels",((Paint)i).ToString());m.color=colors[i];m.SetFloat("_Kind",i);p.surfaces[i]=m;
    }
    p.marks=new Material[8];
    for(int i=0;i<8;i++){p.marks[i]=Mat("Marks","Mark"+i);p.marks[i].SetFloat("_Form",i);}
    p.sky=Mat("Horizon","Sky");p.print=Mat("Impression","Contour");p.trail=p.marks[0];
    p.sun=ink?new Color(1,.9f,.72f):new Color(1,.97f,.95f);p.ambient=colors[0];p.haze=ink?colors[0]:new Color(.52f,.73f,1);
    p.density=ink?.026f:.014f;p.accent=colors[11];p.ink=colors[10];p.power=1.4f;p.outline=ink?.85f:1.02f;
    p.ornament=original.ornament;p.shadows=ink?LightShadows.Soft:LightShadows.Hard;
    p.grade=Asset(dir+"Film.asset",ScriptableObject.CreateInstance<VolumeProfile>());
    if(!p.grade.Has<Bloom>()){
        var bloom=p.grade.Add<Bloom>(true);bloom.threshold.value=1.25f;bloom.intensity.value=ink?0:.08f;
        AssetDatabase.AddObjectToAsset(bloom,p.grade);EditorUtility.SetDirty(p.grade);
    }
    EditorUtility.SetDirty(p);return p;
 }
 [MenuItem("Tools/KADANA/Rebuild Art And Combat Lab")]
 public static void Rebuild(){
    if(EditorApplication.isPlaying||EditorSceneManager.GetActiveScene().isDirty){Debug.LogWarning("Save the open scene before rebuilding");return;}
    if(EditorSceneManager.GetActiveScene().path!="Assets/KADANA/Scenes/ArtLab.unity")LabBuilder.Build();
    var art=Object.FindFirstObjectByType<ArtStyleManager>();
    art.original=AssetDatabase.LoadAssetAtPath<ArtStyleProfile>(root+"Baseline/Neutral.asset");
    art.profiles=new[]{CreateStyle(0,art.original),CreateStyle(1,art.original)};art.index=0;
    PixelLab.AddVariants(art);
    EditorUtility.SetDirty(art);EditorSceneManager.MarkSceneDirty(art.gameObject.scene);
    EditorSceneManager.SaveScene(art.gameObject.scene);AssetDatabase.SaveAssets();Debug.Log("KADANA four profiles ready");
 }
}
}
