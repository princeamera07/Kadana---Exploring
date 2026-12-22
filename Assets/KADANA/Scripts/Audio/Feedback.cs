using UnityEngine;
using static Kadana.Paint;
namespace Kadana {
public partial class Lab {
 float fx=1,gore=1,beat,dust;
 readonly AudioClip[] clips=new AudioClip[15];
 AudioSource audioOut;
 void BuildAudio(){
    audioOut=gameObject.AddComponent<AudioSource>();var random=new System.Random(10);
    int[] notes={81,234,410,63,650,103,152,53,99,320,75,540,55,110,220};
    for(int i=0;i<notes.Length;i++){
        int length=i>=11?9000:i==5||i==10?6200:3400;
        var data=new float[length];
        for(int j=0;j<length;j++){
            float t=j/(float)length;
            float tone=Mathf.Sin(6.283f*notes[i]*j/22050*(i>=11?1:1.35f-.56f*t));
            float noise=(float)random.NextDouble()*2-1;
            if(i==7||i==5)tone=.7f*Mathf.Sin(6.283f*(54+130*(1-t)*(1-t))*j/22050)+.3f*Mathf.Sin(.24f*j)*Mathf.Exp(-12*t);
            data[j]=Mathf.Lerp(tone,noise,i>=11?.02f:i==4||i==2?.87f:.4f)*(1-t)*(1-t)*Mathf.Min(1,t*42);
        }
        clips[i]=AudioClip.Create("Cue "+i,length,1,22050,false);clips[i].SetData(data,0);
    }
 }
 void Sound(int id)=>audioOut.PlayOneShot(clips[id],(id>=8&&id<11?.086f:.22f)*(streak>=10?1.23f:1));
 int bar;
 void Music(float dt){
    if(!started||(beat-=dt)>0)return;
    beat=streak>=10?.125f:.25f;
    audioOut.PlayOneShot(clips[12+(bar++%8==7?2:bar%3==0?1:0)],.044f+.006f*Mathf.Min(active,12));
 }
}
}
