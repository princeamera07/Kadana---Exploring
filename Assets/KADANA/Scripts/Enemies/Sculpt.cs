using UnityEngine;
using System.Collections.Generic;
using static Kadana.Paint;
namespace Kadana {
public partial class Lab {
 // A ring describes height, half-width, half-depth and forward offset.
 readonly Dictionary<string,Mesh> sculptures=new();
 Transform Sculpt(Transform root,Paint tone,Vector3 pivot,string key,params Vector4[] rings){
    if(!sculptures.TryGetValue(key,out var mesh)){
        var verts=new List<Vector3>();var tri=new List<int>();
        for(int j=0;j<rings.Length;j++){
            var ring=rings[j];
            for(int i=0;i<8;i++){
                float angle=(i+.5f)*Mathf.PI*.25f;
                verts.Add(new Vector3(Mathf.Sin(angle)*ring.y,ring.x,ring.w+Mathf.Cos(angle)*ring.z));
                if(j==0)continue;
                int a=(j-1)*8+i,b=(j-1)*8+(i+1)%8;
                tri.AddRange(new[]{a,b,a+8,b,b+8,a+8});
            }
        }
        int end=verts.Count-8;
        for(int i=1;i<7;i++)tri.AddRange(new[]{0,i+1,i,end,end+i,end+i+1});
        mesh=new Mesh{name=key};mesh.SetVertices(verts);mesh.SetTriangles(tri,0);mesh.RecalculateNormals();sculptures.Add(key,mesh);
    }
    var t=Part(root,tone,pivot,Vector3.one).transform;t.GetComponent<MeshFilter>().sharedMesh=mesh;return t;
 }
 Transform Joint(Transform parent,Vector3 pos){
    var t=new GameObject("Joint").transform;t.SetParent(parent,false);t.localPosition=pos;return t;
 }
 void SculptFoe(Foe e,int k){
    float width=k==2?.53f:k==1?.202f:.295f;
    var torso=Joint(e.body,new(0,.88f,0));e.torso=torso;
    Sculpt(torso,Flesh,Vector3.zero,"Ribs"+k,new(-.09f,width*.58f,.16f,0),new(.14f,width*.62f,.15f,0),new(.43f,width,.24f,.055f),new(.55f,width*1.07f,.19f,.03f),new(.67f,.113f,.15f,.06f));
    Sculpt(torso,Shell,Vector3.zero,"Mantle"+k,new(.38f,width,.25f,.05f),new(.55f,width*1.13f,.22f,.02f),new(.67f,.19f,.18f,.08f),new(.77f,.21f,.16f,.055f));
    Sculpt(torso,Flesh,new(0,.69f,.16f),"Mask",new(-.09f,.075f,.075f,.11f),new(.04f,.169f,.17f,.066f),new(.22f,.192f,.18f,0),new(.34f,.11f,.14f,-.04f),new(.37f,.035f,.08f,-.08f));
    Sculpt(torso,Shell,Vector3.zero,"Coat"+k,new(-.26f,width*.95f,.21f,-.087f),new(-.05f,width*.67f,.19f,0),new(.11f,width*.68f,.168f,0));
    for(int s=-1;s<=1;s+=2){
        Part(torso,Eye,new(.082f*s,.808f,.366f),new(.145f,.042f,.048f),PrimitiveType.Cube,s*21);
        Part(torso,Signal,new(.096f*s,.43f,.291f),new(.05f,.23f,.042f),PrimitiveType.Cube,-s*50);
        var spike=Sculpt(torso,k==1?Eye:Shell,new(s*width,.49f,0),"Barb",new(-.12f,.13f,.13f,.04f),new(.17f,.087f,.095f,-.025f),new(.51f,.006f,.015f,-.21f));
        spike.localRotation=Quaternion.Euler(-13,0,-s*(k==2?32:19));spike.localScale=k==2?new(2,1.55f,2):k==0?Vector3.one*.72f:Vector3.one;
        var leg=Sculpt(e.body,Shell,new(s*width*.51f,.89f,0),"Leg",new(-.86f,.082f,.148f,.052f),new(-.76f,.075f,.125f,.04f),new(-.68f,.053f,.063f,0),new(-.43f,.082f,.089f,.052f),new(-.2f,.106f,.124f,-.015f),new(0,.094f,.096f,0));
        var arm=Sculpt(torso,Flesh,new(s*width,.52f,0),"Upper",new(-.45f,.087f,.083f,-.055f),new(-.2f,.108f,.105f,0),new(.01f,.142f,.141f,0),new(.094f,.064f,.08f,0));
        var claw=Sculpt(arm,Shell,new(0,-.38f,-.046f),"Talon",new(-.56f,.011f,.012f,.3f),new(-.38f,.079f,.087f,.13f),new(-.25f,.12f,.115f,.055f),new(-.11f,.133f,.136f,.01f),new(.04f,.067f,.074f,0));
        if(k==2){arm.localScale=new(1.59f,1.12f,1.55f);leg.localScale=new(1.48f,1,1.5f);}
        if(s<0){e.left=arm;e.legL=leg;e.clawL=claw;}else{e.right=arm;e.legR=leg;e.clawR=claw;}
    }
    e.brush=Joint(torso,Vector3.zero);e.badge=Joint(torso,Vector3.zero);
    for(int side=-1;side<=1;side+=2){
        var whisker=Sculpt(e.brush,Bark,new(side*.138f,.86f,.044f),"Ink whisker",new(0,.05f,.046f,0),new(.104f,.057f,.04f,-.13f),new(.19f,.035f,.049f,-.16f),new(.31f,.015f,.012f,-.07f),new(.41f,.003f,.003f,-.21f));
        whisker.localRotation=Quaternion.Euler(0,0,-side*47);
        var tail=Sculpt(e.brush,Poster,new(side*.14f,.54f,-.1f),"Sash",new(-.81f,.004f,.007f,-.71f),new(-.54f,.058f,.017f,-.49f),new(-.31f,.079f,.022f,-.55f),new(.06f,.068f,.03f,-.09f));
        tail.localRotation=Quaternion.Euler(12,0,side*35);
        Part(e.badge,Flash,new(side*width,.51f,.144f),new(.056f,.13f,.045f),PrimitiveType.Cube,-side*32);
    }
    e.brush.gameObject.SetActive(art.IsInk);e.badge.gameObject.SetActive(!art.IsInk);
    e.tell=Sculpt(torso,Eye,new(0,1.31f,0),"Alert",new(-.18f,.014f,.014f,0),new(.024f,.11f,.11f,0),new(.24f,.01f,.01f,0)).gameObject;
 }
 float attackGate;
 void Pose(Foe e,float dt){
    var a=e.agent;float run=Mathf.Sin(clock*a.speed*2+e.side)*Mathf.Min(1,a.velocity.magnitude);
    float wind=e.state==State.Windup?1-Mathf.Clamp01(e.timer/(e.kind==2?.9f:.54f)):0;
    float hit=e.state==State.Attack?1:0;
    e.brush.localRotation=Quaternion.Euler(0,5*Mathf.Sin(5*clock+e.side),0);
    e.react=Mathf.MoveTowards(e.react,0,dt*3.3f);
    float reaction=e.react;
    e.legL.localRotation=Quaternion.Euler(-run*36,0,-7);e.legR.localRotation=Quaternion.Euler(run*36,0,7);
    float angle=-24-134*wind-hit*58-41*reaction;
    e.left.localRotation=Quaternion.Euler(angle+run*32,0,-16-28*wind);e.right.localRotation=Quaternion.Euler(angle-run*32,0,16+28*wind);
    e.clawL.localRotation=e.clawR.localRotation=Quaternion.Euler(-23-34*wind+hit*43,0,0);
    e.torso.localRotation=Quaternion.Euler((e.kind==1?29:9)-wind*31+hit*34-41*reaction,wind*e.side*22,e.twist*reaction+run*5);
    e.body.localPosition=Vector3.up*(.025f+.017f*Mathf.Sin(clock*4)+Mathf.Abs(run)*.062f+e.lift*Mathf.Sin(reaction*Mathf.PI));
 }
 void Fall(Foe e,float dt){
    if(e.death<=0)return;
    e.death=Mathf.Max(0,e.death-dt);float u=1-e.death/.38f;
    e.body.localPosition=e.push*(u*.066f)+Vector3.up*(Mathf.Sin(u*3.14f)*.48f+u*.57f);
    e.body.localRotation=Quaternion.Euler(-82*u,u*e.twist,u*e.twist);
    e.body.localScale=Vector3.one*e.size*(1-u*u);
    if(e.death==0)e.agent.gameObject.SetActive(false);
 }
}
}
