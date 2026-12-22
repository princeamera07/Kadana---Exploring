using UnityEngine;
using static Kadana.Paint;
namespace Kadana {
public partial class Lab {
 Transform garden,ads;
 Transform[] banners=new Transform[8];
 // One mesh per pigment and spatial cell. Colliders remain on the source objects.
 void CombineScenery(Transform root,bool single){
    var groups=new System.Collections.Generic.Dictionary<(int,int,int),System.Collections.Generic.List<CombineInstance>>();
    foreach(var r in root.GetComponentsInChildren<MeshRenderer>(true)){
        if(r.transform.parent!=root||r.name=="Crest"||r.name=="Barricade"||!r.enabled)continue;
        int m=System.Array.IndexOf(art.Current.surfaces,r.sharedMaterial);if(m<0)continue;
        Vector3 p=r.transform.position;
        var key=(m,single?0:Mathf.FloorToInt(p.x/20),single?0:Mathf.FloorToInt(p.z/20));
        if(!groups.TryGetValue(key,out var list))groups[key]=list=new();
        list.Add(new CombineInstance{mesh=r.GetComponent<MeshFilter>().sharedMesh,transform=root.worldToLocalMatrix*r.localToWorldMatrix});
        r.enabled=false;
    }
    foreach(var entry in groups){
        var mesh=new Mesh{name="Sector print",indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
        mesh.CombineMeshes(entry.Value.ToArray(),true,true,false);
        var obj=Part(root,(Paint)entry.Key.Item1,Vector3.zero,Vector3.one);
        obj.GetComponent<MeshFilter>().sharedMesh=mesh;
        runtimeMeshes.Add(mesh);
    }
 }
 readonly System.Collections.Generic.List<Mesh> runtimeMeshes=new();
 void SetDistrict(){
    garden.gameObject.SetActive(art.IsInk);ads.gameObject.SetActive(!art.IsInk);
 }
 void AnimateDistrict(){
    for(int i=0;i<banners.Length;i++)banners[i].localRotation=Quaternion.Euler(0,0,Mathf.Sin(clock*2+i)*5+(i%2==0?-7:7));
 }
 Transform Stroke(Transform root,Vector3 a,Vector3 b,float width,Paint p){
    var t=Sculpt(root,p,a,"Twig",new(0,.52f,.52f,0),new(.47f,.32f,.37f,0),new(1,.071f,.071f,0));
    t.up=b-a;t.localScale=new(width,(b-a).magnitude,width);return t;
 }
 void BuildDistrict(){
    garden=Joint(art.transform,Vector3.zero);ads=Joint(art.transform,Vector3.zero);
    var rng=new System.Random(162);
    float R()=> (float)rng.NextDouble();
    for(int i=0;i<8;i++){
        int s=i%2==0?1:-1;
        Vector3 p=new(s*(i<2?5.42f:i<6?14.8f:6.68f),i>=2&&i<6?3:0,i<2?-3:i<4?8:i<6?15:21);
        var elbow=p+new Vector3(-s*.94f,2.47f,0);
        Stroke(garden,p,elbow,.62f,Bark);
        for(int j=0;j<5;j++){
            var crown=elbow+new Vector3(-s*(R()*3-1),.72f+R()*2.5f,R()*4-2);
            Stroke(garden,elbow,crown,.25f,Bark);
            for(int k=0;k<3;k++){
                var tip=crown+new Vector3(R()*1.9f-1,R()*.65f,R()*1.26f-.6f);
                Stroke(garden,Vector3.Lerp(elbow,crown,.68f),tip,.105f,Bark);
                var tuft=Sculpt(garden,i%3==0?Poster:Leaf,tip,"Cloud pine",new(-.26f,.45f,.46f,0),new(0,1.35f,.97f,0),new(.33f,.92f,.58f,0),new(.54f,.2f,.31f,0));
                tuft.localScale=Vector3.one*(.48f+R()*.64f);
            }
        }
        var sign=Joint(ads,p+Vector3.up*3.7f);banners[i]=sign;
        Part(sign,Trim,Vector3.zero,new(2.3f,3.6f,.22f));
        Part(sign,i%3==0?Glass:Poster,new(0,0,-.13f),new(2.1f,3.35f,.08f));
        for(int j=0;j<3;j++)Part(sign,j==0?Steel:Signal,new(.21f*j-.29f,.19f*j-.14f,-.21f),new(.25f,1.6f,.056f),PrimitiveType.Cube,-29);
        Part(sign,Steel,new(0,-1.25f,-.21f),new(1.64f,.105f,.02f));
        Stroke(ads,p,p+Vector3.up*3,.37f,Trim);
    }
    for(int j=0;j<24;j++){
        float x=(R()-.5f)*9;var p=new Vector3(x,.024f,R()*38-17);
        for(int i=0;i<4;i++){
            var end=p+new Vector3(R()*1.5f-.8f,0,R()*1.12f);
            Stroke(art.transform,p,end,.035f+R()*.056f,Trim);p=end;
        }
    }
    for(int s=-1;s<=1;s+=2){
        for(int i=0;i<8;i++){
            float x=(i%2==0?7.8f:12)*s;
            var anchor=new Vector3(x,6+R()*2,22+R()*2);
            Part(art.transform,Trim,anchor,new(1,3,2),PrimitiveType.Cube,R()*47);
            Stroke(art.transform,anchor,anchor+new Vector3(-s*1.5f,2.7f,0),.11f,Trim);
        }
        for(int j=0;j<3;j++){
            var p=new Vector3(3.24f*s,.46f,-12+j*2.6f);
            if(s>0&&j!=1)Part(art.transform,Trim,p+Vector3.forward*(j==0?1.74f:-1.12f),new(.26f,.85f,.85f),PrimitiveType.Sphere);
        }
        for(int i=0;i<6;i++){
            var p=new Vector3(s*(6+i*4),6,44);
            Stroke(garden,p,p+new Vector3(s*2,9+R()*12,0),12,Leaf);
            Part(ads,Glass,p+Vector3.up*6,new(3.7f,9+R()*15,5),PrimitiveType.Cube,s*6);
        }
    }
 }
}
}
