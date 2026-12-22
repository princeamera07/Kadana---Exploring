using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.IO;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEditor.Media;
#endif
namespace Kadana {
public partial class Lab {
 bool staging,still,stageWall,stageFixed;
 Key stagePress;
 Vector2 stageMove;
#if UNITY_EDITOR
 readonly string[] scenarios={"01-Street","02-Sprint","03-Katana","04-Slam","05-Wall","06-Empowered","07-Horde","08-Death"};
 readonly List<Foe> cast=new();
 void Place(int kind,float x,float z){
    Spawn(kind);
    foreach(var f in pool)if(f.live&&!cast.Contains(f)){
        var target=new Vector3(x,0,z);
        f.agent.Warp(target);f.agent.transform.rotation=Quaternion.Euler(0,180,0);
        f.agent.isStopped=stageFixed;cast.Add(f);return;
    }
 }
 void SetStage(int scene,int id){
    Restart();cast.Clear();Style(id);stagePress=Key.None;stageMove=Vector2.zero;
    stageWall=scene==4;stageFixed=scene!=6;noHud=true;god=true;freeze=false;
    float z=scene<2?-15:scene==4?-12:1;
    motor.enabled=false;transform.position=new Vector3(stageWall?-5.44f:0,scene==3?5.1f:stageWall?1.08f:.035f,z);motor.enabled=true;
    if(scene==1||stageWall)stageMove=Vector2.up;
    if(scene==2||scene==3||scene==5){
        Place(0,-.81f,3.12f);Place(2,.17f,3.55f);Place(0,1.17f,3);
        if(scene!=3)pitch=7;
        if(scene==5){streak=10;remaining=5;ignite=.5f;}
    }
    if(scene==3){weapon=1;pitch=31;vertical=-5;}
    if(scene==4){Place(2,-5,-5);velocity=Vector3.forward*10;}
    if(scene==6)for(int i=0;i<24;i++)Place(i%3,(i%6-2.5f)*1.35f,5+i/6*2.45f);
    if(scene==7){Place(1,0,3);weapon=1;pitch=14;}
    Look(0);Animate(0);
 }
 void StageInput(int scene,int frame){
    stagePress=Key.None;
    if(scene==1&&frame==23)stagePress=Key.LeftCtrl;
    if(scene==3&&frame==1)stagePress=Key.C;
    if(scene==3&&frame==0||scene==4&&frame==17||scene==7&&frame==1||
       (scene==2||scene==5)&&(frame==1||frame==22||frame==46)){
        queued=weapon;queueBig=scene==7;buffer=.25f;
    }
 }
 IEnumerator Reel(){
    yield return null;
    string dir=Path.Combine(Directory.GetParent(Application.dataPath).FullName,"Comparisons","Combat-"+System.DateTime.Now.ToString("HHmmss"));
    Directory.CreateDirectory(dir);
    int w=Screen.width/2*2,h=Screen.height/2*2;
    var tex=new Texture2D(w,h,TextureFormat.RGBA32,false);
    var wait=new WaitForEndOfFrame();
    bool prior=UnityEditor.ShaderUtil.allowAsyncCompilation;
    UnityEditor.ShaderUtil.allowAsyncCompilation=false;
    Time.captureFramerate=60;Application.runInBackground=true;staging=true;
    var attrs=new VideoTrackAttributes{width=(uint)w,height=(uint)h,frameRate=new MediaRational(30),includeAlpha=false};
    Debug.Log("DUAL start "+dir);
    try{
        for(int id=0;id<art.profiles.Length;id++){
            string name=art.profiles[id].name;
            MediaEncoder encoder=null;
            try{encoder=new MediaEncoder(Path.Combine(dir,name+".mp4"),attrs);}
            catch(System.Exception err){Debug.LogWarning("DUAL encoder "+err.Message);}
            try{
                for(int s=0;s<8;s++){
                    still=true;Time.timeScale=0;Random.InitState(78+s);SetStage(s,id);
                    for(int n=0;n<4;n++)yield return null;
                    while(UnityEditor.ShaderUtil.anythingCompiling)yield return null;
                    int snap=new[]{15,27,14,29,26,14,42,53}[s];
                    float maxTilt=0;int topHits=0;
                    still=false;Time.timeScale=1;
                    for(int n=0;n<72;n++){
                        StageInput(s,n);yield return null;yield return wait;
                        maxTilt=Mathf.Max(maxTilt,Mathf.Abs(tilt));topHits=Mathf.Max(topHits,touched.Count);
                        if(n%2==0||n==snap){
                            tex.ReadPixels(new Rect(0,0,w,h),0,0,false);tex.Apply(false);
                            if(n==snap)File.WriteAllBytes(Path.Combine(dir,scenarios[s]+"-"+name+".png"),tex.EncodeToPNG());
                            if(n%2==0)encoder?.AddFrame(tex);
                        }
                    }
                    bool ok=s switch {0=>velocity.magnitude<.1f,1=>transform.position.z> -3,2=>shots==3&&hits>=2&&topHits>=2,
                      3=>motor.isGrounded&&cast[1].life<300,4=>maxTilt>4&&hits>=1,5=>streak>=10&&hits>=2,6=>active==24,7=>kills==1,_=>false};
                    Debug.Log($"DUAL {name} {scenarios[s]} {(ok?"PASS":"FAIL")} hits {hits}/{shots} kills {kills} pos {transform.position} tilt {maxTilt}");
                    if(s==6){
                        still=true;Time.timeScale=0;gray=true;
                        yield return null;yield return wait;
                        tex.ReadPixels(new Rect(0,0,w,h),0,0,false);tex.Apply(false);
                        File.WriteAllBytes(Path.Combine(dir,"09-Grey-"+name+".png"),tex.EncodeToPNG());gray=false;
                    }
                }
            }finally{encoder?.Dispose();}
        }
    }finally{
        Destroy(tex);Time.captureFramerate=0;Time.timeScale=1;staging=still=false;
        UnityEditor.ShaderUtil.allowAsyncCompilation=prior;
        Debug.Log("DUAL done "+dir);UnityEditor.EditorApplication.isPlaying=false;
    }
 }
#endif
}
}
