using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Attach translations to the same RectTransforms as their English equivalents.
// All offsets are in local sprite units. The original button receives all input.
public static class CanvasZH {
    const string Layer="FacenookCN.";
    static readonly Color32 White=new Color32(255,255,255,255);
    static readonly Color32 Lemon=new Color32(255,255,188,255);
    static readonly Color32 Ink=new Color32(0,0,105,255);
    static readonly Color32 Blue=new Color32(64,131,255,255);
    static readonly Color32 Wood=new Color32(137,94,63,255);
    static readonly Color32 Sand=new Color32(225,198,169,255);
    sealed class Layout {
        public RectTransform host;
        public TMP_FontAsset font;
        float width,height,ratio;
        public Layout(Image img,string key, TMP_FontAsset face) {
            font=face;
            RectTransform r=img.rectTransform;
            width=img.sprite.rect.width;
            height=img.sprite.rect.height;
            ratio=r.rect.height/height;
            if(ratio<.01f)ratio=1;
            host=New(r,Layer+key);
            host.anchorMin=Vector2.zero;
            host.anchorMax=Vector2.one;
            host.offsetMin=host.offsetMax=Vector2.zero;
            host.gameObject.AddComponent<LayoutElement>().ignoreLayout=true;
        }
        static RectTransform New(RectTransform parent,string name){
            var obj=new GameObject(name,typeof(RectTransform));
            obj.layer=parent.gameObject.layer;
            var x=(RectTransform)obj.transform;
            x.SetParent(parent,false);
            return x;
        }
        RectTransform Box(string name,float x,float y,float w,float h){
            var q=New(host,name);
            q.anchorMin=new Vector2(x/width,1-(y+h)/height);
            q.anchorMax=new Vector2((x+w)/width,1-y/height);
            q.offsetMin=Vector2.zero;
            q.offsetMax=Vector2.zero;
            return q;
        }
        public void Panel(float x,float y,float w,float h,Color32 c){
            var panel=Box("Paper",x,y,w,h).gameObject.AddComponent<Image>();
            panel.raycastTarget=false;
            panel.color=c;
        }
        public TextMeshProUGUI Line(string key,float x,float y,float w,float h,float em,Color32 color,bool bold){
            var q=Box(key,x,y,w,h);
            var txt=q.gameObject.AddComponent<TextMeshProUGUI>();
            if(font!=null)txt.font=font;
            q.sizeDelta=Vector2.zero;
            q.anchoredPosition=Vector2.zero;
            txt.raycastTarget=false;
            txt.enableAutoSizing=false;
            txt.fontSize=em*ratio;
            txt.fontStyle=bold?FontStyles.Bold:FontStyles.Normal;
            txt.color=color;
            txt.alignment=TextAlignmentOptions.Center;
            txt.enableWordWrapping=false;
            txt.overflowMode=TextOverflowModes.Overflow;
            txt.text=FacenookZH.Text("@"+key);
            q.gameObject.AddComponent<CenterLabelZH>();
            return txt;
        }
    }
    public static void Localize(object target){
        Component view=target as Component;
        if(view==null)return;
        try{
            var source=view.GetComponentInChildren<TextMeshProUGUI>(true);
            TMP_FontAsset face=source!=null?source.font:TMP_Settings.defaultFontAsset;
            foreach(Image img in view.GetComponentsInChildren<Image>(true)){
                if(img==null)continue;
                string n=img.sprite==null?"":img.sprite.name;
                if(n.StartsWith("cfb_react7_"))n="cfb_react7";
                bool calendar=n.StartsWith("fb_news_event_ch");
                if(!calendar && n!="cfb_img2" && n!="cfb_img1" && n!="cfb_react7" &&
                   n!="farm_title" && n!="farm_ui_shop_button" && n!="farm_ui_back_button" && n!="farmville"){
                    if(img.transform.childCount>0)HideOther(img,"");
                    continue;
                }
                if(HideOther(img,Layer+n))continue;
                Layout a=new Layout(img,n,face);
                if(n=="cfb_img2") {
                    // The smiley occupies the middle left of the post in the original.
                    a.Panel(0,0,160,27,Lemon);
                    a.Panel(77,25,83,21,Lemon);
                    a.Panel(82,44,78,42,Lemon);
                    a.Panel(76,83,84,15,Lemon);
                    a.Panel(64,96,96,10,Lemon);
                    a.Panel(0,104,160,16,Lemon);
                    a.Line("MemeTitle",0,1,160,23,12.1f,Ink,true);
                    for(int i=0;i<4;i++)a.Line("MemeBody"+(i+1),82,25.5f+17.5f*i,77,17.5f,10.85f,Ink,false);
                    a.Line("MemePunch",0,102,160,17,12.1f,Ink,true);
                } else if(n=="cfb_img1"){
                    a.Panel(39,25,85,15,new Color32(82,79,159,255));
                    a.Panel(53,41,54,14,new Color32(89,85,166,255));
                    a.Line("MemoryYear",15,21.5f,130,20,11f,White,true);
                    a.Line("MemoryDay",15,37.5f,130,20,11f,White,true);
                } else if(n=="cfb_react7"){
                    a.Panel(2,5,15,9,Blue);
                    var label=a.Line("Skip",0,-.1f,19,19,6.7f,White,true);
                    var fx=a.host.gameObject.AddComponent<SkipLabelZH>();
                    fx.image=img;fx.label=label.rectTransform;
                } else if(calendar){
                    a.Panel(2,1,13,6,new Color32(201,74,69,255));
                    a.Line("Event"+n.Substring(n.Length-1),2,.6f,13,6.4f,4.9f,White,true);
                } else if(n=="farm_title"){
                    a.Panel(6,2,92,20,new Color32(26,96,48,255));
                    a.Panel(7,3,90,18,new Color32(255,239,161,255));
                    a.Panel(8,4,88,16,new Color32(91,55,32,255));
                    a.Line("Farm",8,3.5f,88,16,12.6f,new Color32(255,245,184,255),true);
                } else {
                    bool field=n=="farmville";
                    float x=field?2:0, y=field?1:0;
                    a.Panel(x+1,y+.75f,17,4.5f,Wood);
                    a.Line(n=="farm_ui_back_button"?"Back":"Shop",x,y-.1f,19,6,4.8f,White,true);
                }
            }
        }catch(Exception e){Debug.LogError("[EmilyZH] layout "+e);}
    }
    static bool HideOther(Image img,string id){
        bool exists=false;
        Transform t=img.transform;
        for(int i=0;i<t.childCount;i++){
            var child=t.GetChild(i);
            if(!child.name.StartsWith(Layer))continue;
            bool use=child.name==id;
            if(child.gameObject.activeSelf!=use)child.gameObject.SetActive(use);
            exists|=use;
        }
        return exists;
    }
}
// In this version TMP converts alignment enums on first activation of hidden objects.
public sealed class CenterLabelZH:MonoBehaviour {
    void Start(){
        var t=GetComponent<TextMeshProUGUI>();
        t.rectTransform.sizeDelta=Vector2.zero;
        t.alignment=TextAlignmentOptions.Center;
        t.enableWordWrapping=false;
    }
}
public sealed class SkipLabelZH:MonoBehaviour {
    public Image image;
    public RectTransform label;
    Sprite last;
    void LateUpdate(){
        if(image==null||label==null||last==image.sprite)return;
        last=image.sprite;
        string key=last==null?"":last.name;
        if(!key.StartsWith("cfb_react7_"))return;
        label.anchoredPosition=new Vector2(0,key.EndsWith("_0")?0:label.rect.height*.055f);
    }
}
