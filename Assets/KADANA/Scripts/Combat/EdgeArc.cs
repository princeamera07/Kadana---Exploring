using UnityEngine;
using static Kadana.Paint;
namespace Kadana {
public partial class Lab {
 const int Samples=18;
 readonly Vector3[] edgeVertices=new Vector3[Samples*2];
 readonly Vector2[] edgeUV=new Vector2[Samples*2];
 readonly Color[] edgeColor=new Color[Samples*2];
 readonly Vector3[] tips=new Vector3[Samples],bases=new Vector3[Samples];
 readonly float[] stamps=new float[Samples];
 int knots;
 Mesh edgeMesh;
 MeshRenderer edgeRenderer;
 void EdgeSetup(){
    edgeMesh=new Mesh{name="Blade sweep"};edgeMesh.MarkDynamic();
    var go=new GameObject("Edge wake",typeof(MeshFilter),typeof(MeshRenderer));
    go.GetComponent<MeshFilter>().sharedMesh=edgeMesh;edgeRenderer=go.GetComponent<MeshRenderer>();
    edgeRenderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
    int[] indices=new int[6*(Samples-1)];
    for(int i=0;i<Samples-1;i++){
        int j=2*i,k=i*6;
        indices[k]=j;indices[k+1]=j+1;indices[k+2]=j+2;
        indices[k+3]=j+1;indices[k+4]=j+3;indices[k+5]=j+2;
    }
    edgeMesh.vertices=edgeVertices;edgeMesh.triangles=indices;
 }
 void EdgeStep(bool add){
    if(add){
        for(int i=Samples-1;i>0;i--){tips[i]=tips[i-1];bases[i]=bases[i-1];stamps[i]=stamps[i-1];}
        knots=Mathf.Min(knots+1,Samples);
        tips[0]=grip.TransformPoint(new Vector3(-.036f,1.21f,0));bases[0]=grip.TransformPoint(Vector3.up*.36f);stamps[0]=clock;
    }
    while(knots>0&&clock-stamps[knots-1]>.176f)knots--;
    edgeRenderer.enabled=knots>1&&fx>0;if(!edgeRenderer.enabled)return;
    Color pigment=Pigment(streak>=10?Flash:art.IsInk?Trim:Blood);
    for(int i=0;i<Samples;i++){
        int k=Mathf.Min(i,knots-1);float u=(clock-stamps[k])/.176f;
        var mid=(tips[k]+bases[k])*.5f;
        var side=(tips[k]-bases[k]+cam.transform.up*.225f)*(1-u*u)*(.35f+.16f*Mathf.Sin(u*3.14f))*(streak>=10?1.26f:1);
        edgeVertices[2*i]=mid-side;edgeVertices[2*i+1]=mid+side;
        edgeUV[2*i]=new(u,0);edgeUV[2*i+1]=new(u,1);
        pigment.a=Mathf.Min(1,fx)*(1-u*u)*.84f;edgeColor[2*i]=edgeColor[2*i+1]=pigment;
    }
    edgeMesh.vertices=edgeVertices;edgeMesh.uv=edgeUV;edgeMesh.colors=edgeColor;edgeMesh.RecalculateBounds();
 }
}
}
