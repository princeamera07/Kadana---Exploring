using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System;

namespace Kadana {
public static class PixelLab {
    const string Root="Assets/KADANA/ArtStyles";
    const string ScenePath="Assets/KADANA/Scenes/ArtLab.unity";
    const int N=64;

    // Linear data tile. R is tone (0.5 neutral), G is a glint, B is a secondary pigment.
    // Draw clusters and stepped highlights on an integer grid, including across seams.
    static Texture2D Tile(Paint role,bool ink,string path){
        var map=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if(!map){
            map=new Texture2D(N,N,TextureFormat.RGBA32,true,true);
            AssetDatabase.CreateAsset(map,path);
        }
        map.wrapMode=TextureWrapMode.Repeat;
        map.filterMode=FilterMode.Point;
        map.anisoLevel=0;
        var pixels=new Color32[N*N];
        var random=new System.Random(137+(int)role*41+(ink?7:0));
        int R(int max)=>random.Next(max);
        void Dot(int x,int y,int shade,int light=0,int tint=0){
            pixels[(y&63)*N+(x&63)]=new Color32((byte)shade,(byte)light,(byte)tint,255);
        }
        void Bar(int x,int y,int w,int h,int tone,int light=0,int tint=0){
            for(int j=0;j<h;j++)for(int i=0;i<w;i++)Dot(x+i,y+j,tone,light,tint);
        }
        void Cluster(int x,int y,int w,int h,int tone,int glint=0,int tint=0){
            for(int j=0;j<h;j++){
                int pad=Mathf.Abs(h/2-j)*w/(h+2);
                Bar(x+pad+R(2),y+j,Math.Max(1,w-2*pad-R(2)),1,tone,glint,tint);
            }
        }
        Bar(0,0,N,N,128);
        for(int k=0;k<94;k++)Cluster(R(N),R(N),2+R(8),1+R(4),R(2)==0?104:145);
        switch(role){
            case Paint.Asphalt:
                for(int k=0;k<84;k++){
                    int x=R(N),y=R(N),w=R(5)+2;
                    Cluster(x,y,w,2+R(3),65+R(35));
                    Bar(x+1,y,w/2,1,165);
                }
                for(int k=0;k<5;k++){
                    int x=R(N),y=R(N);
                    for(int j=0;j<9;j++){
                        if(R(3)>0)Dot(x,y+1,165);
                        Dot(x,y,53);x++;y+=R(2);
                    }
                }
                break;
            case Paint.Cement:
                for(int y=0;y<N;y+=16)for(int x=0;x<N;x+=32){
                    int a=x+y%32;
                    Bar(a,y,32,1,76);Bar(a,y,1,16,81);
                    Bar(a+1,y+1,29,1,161);Bar(a+1,y+2,1,9,149);
                    for(int j=0;j<5;j++)Cluster(a+R(30),y+R(4),1+R(7),1+R(3),88+R(26));
                    if(!ink){Bar(a+3,y+4,2,2,68);Dot(a+4,y+4,176);}
                }
                break;
            case Paint.Glass:
                for(int y=0;y<N;y++)for(int x=0;x<N;x++){
                    int d=(x-y/2+64)%32;
                    if(d<5||d==8)Dot(x,y,182,ink?18:48);
                    if(x%32<2||y%32<2)Dot(x,y,51);
                    if(x%32==2||y%32==2)Dot(x,y,172);
                }
                break;
            case Paint.Signal: case Paint.Poster:
                for(int y=0;y<N;y++)for(int x=0;x<N;x++){
                    if(((x-y+64)%32)<6)Dot(x,y,79);
                    if(y%32==0)Dot(x,y,54);
                    if(y%32==1)Dot(x,y,171);
                }
                for(int i=0;i<29;i++)Cluster(R(N),R(N),2+R(3),2,78,75);
                break;
            case Paint.Trim: case Paint.Shell:
                int step=role==Paint.Trim?32:16;
                for(int y=0;y<N;y+=step)for(int x=0;x<N;x+=step){
                    Bar(x,y,step,1,36);Bar(x,y,1,step,38);
                    Bar(x+2,y+1,step-3,1,197,26);Bar(x+1,y+1,1,step-5,169,13);
                    for(int j=0;j<4;j++)Bar(x+step-6-j,y+step-3-j,5,1,70);
                    Bar(x+3,y+3,2,2,48);Dot(x+3,y+4,201,68);
                }
                break;
            case Paint.Flesh: case Paint.Blood:
                for(int k=0;k<40;k++){
                    int x=R(N),y=R(N);
                    for(int i=0;i<4+R(6);i++){
                        Bar(x,y,1+R(2),1,58);Dot(x+2,y,173);x+=R(2);y++;
                    }
                }
                break;
            case Paint.Steel: case Paint.Flash: case Paint.Eye:
                for(int y=0;y<N;y++)for(int x=0;x<N;x++){
                    int d=(x+y/2)%16;
                    if(d<3||d==5)Dot(x,y,213,87);
                    if(d>=12)Dot(x,y,75);
                    if((x%12==3)&&(y%5==0))Dot(x,y,216,112);
                }
                break;
            case Paint.Grip:
                for(int y=0;y<N;y++)for(int x=0;x<N;x++){
                    int d=(x+y)%8;
                    if(d==0)Dot(x,y,35);
                    if(d==1)Dot(x,y,215,32);
                    if((x-y+64)%16==0&&d>2)Dot(x,y,94,0,103);
                }
                break;
            case Paint.Leaf: case Paint.Bark:
                for(int k=0;k<84;k++){
                    int x=R(N),y=R(N),w=role==Paint.Leaf?6:2;
                    Cluster(x,y,w,6,65);
                    Cluster(x,y+2,w,4,165,17);
                }
                break;
        }
        for(int i=0;i<80;i++)Dot(R(N),R(N),i%3==0?184:84);
        map.SetPixels32(pixels);map.Apply(true);EditorUtility.SetDirty(map);
        return map;
    }

    static Material Copy(Material source,string path){
        var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!mat){mat=new Material(source);AssetDatabase.CreateAsset(mat,path);}
        else {mat.shader=source.shader;mat.CopyPropertiesFromMaterial(source);}
        mat.EnableKeyword("KADANA_TEXELS");
        EditorUtility.SetDirty(mat);return mat;
    }
    static ArtStyleProfile Variant(ArtStyleProfile source,bool ink){
        string label=ink?"Pixel Sumi":"Pixel Voltage";
        string dir=Root+"/"+label;
        if(!AssetDatabase.IsValidFolder(dir))AssetDatabase.CreateFolder(Root,label);
        string path=dir+"/"+label+".asset";
        var p=AssetDatabase.LoadAssetAtPath<ArtStyleProfile>(path);
        if(!p){p=UnityEngine.Object.Instantiate(source);AssetDatabase.CreateAsset(p,path);}
        else EditorUtility.CopySerialized(source,p);
        p.name=label;
        p.parentStyle=source;p.filtering=FilterMode.Point;
        p.surfaces=new Material[source.surfaces.Length];
        for(int i=0;i<p.surfaces.Length;i++){
            string file=dir+"/"+(Paint)i;
            var m=Copy(source.surfaces[i],file+".mat");
            m.SetTexture("_Tile",Tile((Paint)i,ink,file+".asset"));
            p.surfaces[i]=m;
        }
        p.marks=new Material[source.marks.Length];
        for(int j=0;j<p.marks.Length;j++)p.marks[j]=Copy(source.marks[j],dir+"/Mark"+j+".mat");
        p.trail=p.marks[0];p.sky=Copy(source.sky,dir+"/Sky.mat");
        EditorUtility.SetDirty(p);return p;
    }

    public static void AddVariants(ArtStyleManager art){
        var sumi=art.profiles[0];var voltage=art.profiles[1];
        art.profiles=new[]{sumi,voltage,Variant(sumi,true),Variant(voltage,false)};
        EditorUtility.SetDirty(art);
    }
    [MenuItem("Tools/KADANA/Refresh Pixel Styles")]
    public static void RefreshStyles(){
        var scene=EditorSceneManager.GetActiveScene();
        if(EditorApplication.isPlayingOrWillChangePlaymode||scene.path!=ScenePath||scene.isDirty){
            Debug.LogWarning("Open the saved ArtLab scene in Edit Mode first.");return;
        }
        var art=UnityEngine.Object.FindFirstObjectByType<ArtStyleManager>();
        if(!art||art.gameObject.scene!=scene||art.profiles.Length<2)return;
        AddVariants(art);
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();Debug.Log("KADANA four styles saved.");
    }
}
}
