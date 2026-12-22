using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
namespace Kadana {
public class ArtStyleManager : MonoBehaviour {
    public ArtStyleProfile[] profiles;
    public ArtStyleProfile original;
    public Light keyLight;
    public Volume volume;
    public ArtStyleProfile Current=>profiles[index];
    public bool IsInk => (Current.parentStyle ? Current.parentStyle : Current)==profiles[0];
    public int index;
    public float power,fog,outline;
    public LightShadows shadows;
    public readonly List<MeshFilter> ornaments=new(),fragments=new();
    readonly List<(Renderer r,int id)> bindings=new();
    public void Bind(Renderer r,Paint p){
        bindings.Add((r,(int)p));r.sharedMaterial=Current.surfaces[(int)p];
    }
    public void Init(){
        foreach(var r in GetComponentsInChildren<MeshRenderer>(true))
            for(int i=0;i<original.surfaces.Length;i++)if(r.sharedMaterial==original.surfaces[i]){
                Bind(r,(Paint)i);if(r.name=="Crest")ornaments.Add(r.GetComponent<MeshFilter>());break;
            }
        Switch(0);
    }
    public void Switch(int id){
        index=id;var p=Current;
        foreach(var b in bindings)b.r.sharedMaterial=p.surfaces[b.id];
        foreach(var mesh in ornaments)mesh.sharedMesh=p.ornament;
        foreach(var mesh in fragments)mesh.sharedMesh=p.fragment;
        keyLight.color=p.sun;power=p.power;fog=p.density;outline=p.outline;shadows=p.shadows;
        RenderSettings.ambientMode=AmbientMode.Flat;RenderSettings.ambientLight=p.ambient;
        RenderSettings.skybox=p.sky;RenderSettings.fog=true;RenderSettings.fogMode=FogMode.ExponentialSquared;
        RenderSettings.fogColor=p.haze;volume.sharedProfile=p.grade;Apply();
    }
    public void Apply(){
        keyLight.intensity=power;keyLight.shadows=shadows;RenderSettings.fogDensity=fog;
    }
}
}
