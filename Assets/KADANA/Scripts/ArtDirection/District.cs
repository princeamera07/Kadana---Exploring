using UnityEngine;
using static Kadana.Paint;
namespace Kadana {
public partial class Lab {
 void Dress(){
    var root=art.transform;
    foreach(var box in crates){
        var t=box.transform;
        for(int s=-1;s<=1;s+=2){
            Part(t,Trim,new(0,s*.37f,0),new(1.018f,.07f,1.018f));
            Part(t,Steel,new(s*.39f,0,0),new(.055f,1.02f,1.023f));
            Part(t,Trim,new(0,0,s*.51f),new(.42f,.42f,.018f),PrimitiveType.Cube,45);
            Part(t,Signal,new(0,0,s*.525f),new(.14f,.14f,.018f),PrimitiveType.Cube,45);
        }
    }
    foreach(int s in new[]{-1,1}){
        for(int j=0;j<3;j++){
            float x=s*(4.3f+j*1.55f);
            Part(root,Cement,new(x,4.52f,22.45f),new(1.35f,.9f,.18f));
            Part(root,Trim,new(x,4.52f,22.32f),new(.21f,.79f,.12f),PrimitiveType.Cube,-33*s);
        }
        for(int i=0;i<9;i++){
            float z=7.4f+i*1.1f;
            Part(root,Trim,new(8.49f*s,1.37f,z),new(.085f,2.68f,.08f));
            Part(root,Signal,new(8.44f*s,2.28f,z),new(.095f,.53f,.19f));
        }
        for(int i=0;i<7;i++){
            float x=s*(4.8f+i*.72f);
            Part(root,Cement,new(x,.012f,5),new(.32f,.012f,1.4f)).transform.localRotation=Quaternion.Euler(0,28*s,0);
        }
        for(int i=0;i<4;i++){
            float z=-14+i*8;
            float x=(z<0?5.83f:15.84f)*s;
            Part(root,Trim,new(x,2.68f,z),new(.2f,5.36f,.2f));
            Part(root,Trim,new(x-s*.75f,5.27f,z),new(1.66f,.17f,.31f));
            Part(root,Eye,new(x-s*1.19f,5.17f,z),new(.71f,.08f,.235f));
        }
        // Splayed pieces of broken concrete and exposed reinforcing bars.
        for(int i=0;i<8;i++){
            float x=s*(7.3f+i*.85f);
            Part(root,i%2==0?Trim:Cement,new(x,.24f,22.09f),new(.69f,.44f+i%3*.24f,.92f),PrimitiveType.Cube,37*i);
            Part(root,Trim,new(x,.62f,22.21f),new(.044f,1.3f,.044f),PrimitiveType.Cube,25*s);
        }
        for(int i=0;i<5;i++){
            Part(root,Signal,new(s*3.76f,1.5f,25+i*3),new(.095f,2.95f,.24f));
            Part(root,Trim,new(s*3.64f,2.7f,25+i*3),new(.19f,.44f,.39f));
        }
    }
 }
}
}
