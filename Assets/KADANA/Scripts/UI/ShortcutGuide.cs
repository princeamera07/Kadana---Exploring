using UnityEngine;
namespace Kadana {
public partial class Lab {
    bool showShortcuts;
    GUIStyle guideText;
    static readonly string[] Keys={"WASD","Shift","Space","Ctrl","C","LMB / RMB","Q / Wheel","F","E","Tab","G","F7 / F8","F9","R / Esc"};
    static readonly string[] Actions={"Move","Sprint","Jump / hold to wall-run","Dash","Slide / air slam","Attack / heavy","Switch weapon","Shove","Heal in refuge","Developer panel","Greyscale","Performance / HUD","Capture all styles","Restart / pause"};
    static readonly string[] StyleKeys={"F1","F2","F3","F4"};
    void GuideLabel(float x,float y,float width,string title,Color color,bool bold=false){
        guideText??=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleLeft,clipping=TextClipping.Clip,padding=new RectOffset()};
        guideText.fontSize=15;
        guideText.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;
        guideText.normal.textColor=gray?new Color(color.grayscale,color.grayscale,color.grayscale):color;
        GUI.Label(new Rect(x,y,width,22),title,guideText);
    }
    void ShortcutGuide(float screenWidth,float screenHeight){
        if(Event.current.type!=EventType.Repaint)return;
        float x=22,y=overlay?66:22;
        Color panelInk=new(.025f,.029f,.068f,.91f);
        Color accent=art.Current.accent;
        Color quiet=new(.78f,.82f,.89f);
        var matrix=GUI.matrix;
        float fit=Mathf.Min(1,(screenWidth*.5f-28)/312f,(screenHeight-y-116)/424f);
        GUIUtility.ScaleAroundPivot(Vector2.one*Mathf.Clamp(fit,.6f,1),new Vector2(x,y));
        RectFill(x,y,312,showShortcuts?424:94,panelInk);
        RectFill(x,y,3,94,accent);
        for(int i=0;i<art.profiles.Length&&i<4;i++){
            float left=x+13+(i%2)*146,top=y+9+(i/2)*26;
            bool selected=art.index==i;
            RectFill(left,top,29,21,selected?accent:new Color(.23f,.25f,.33f,.85f));
            GuideLabel(left+5,top,25,StyleKeys[i],selected?Color.black:Color.white,true);
            GuideLabel(left+36,top,112,art.profiles[i].name,selected?accent:quiet,selected);
        }
        RectFill(x+13,y+61,284,1,new Color(1,1,1,.19f));
        GuideLabel(x+16,y+66,141,showShortcuts?"H   Close controls":"H   All controls",Color.white,true);
        GuideLabel(x+160,y+66,145,"Tab   Lab",quiet);
        if(showShortcuts){
            for(int i=0;i<Keys.Length;i++){
                float top=y+94+i*23;
                GuideLabel(x+16,top,96,Keys[i],accent,true);
                GuideLabel(x+117,top,191,Actions[i],Color.white);
            }
        }
        GUI.matrix=matrix;
    }
}
}
