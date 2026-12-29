using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public static class FacenookZH {
    static string folder;
    static Dictionary<ulong,string> labels;
    static string Folder {
        get { if (folder==null) folder=Path.GetFullPath(Path.Combine(Application.dataPath,"../zh"));return folder; }
    }
    public static string SavePath() {
        string path=Path.Combine(Folder, "../../saves");
        path=Path.GetFullPath(path);
        if(!Directory.Exists(path)) Directory.CreateDirectory(path);
        return path;
    }
    public static void Boot() {BridgeZH.glyphs = Font; BridgeZH.labels=Text; Debug.Log("[EmilyZH] ready");}
    public static void Font(object field) {TmpFont.Ensure(field as TMP_Text,Folder);}
    static readonly Regex Clock = new Regex(@"(?<![A-Za-z0-9])([0-9]{1,2}):([0-9]{2})(am|pm)(?![a-zA-Z])",RegexOptions.CultureInvariant);
    static readonly Regex ShortDate = new Regex(@"(?<![0-9/])([01]?[0-9])/([0-3]?[0-9])/([0-9]{2})(?![0-9/])");
    static readonly string[] Cast={"马特 格尔斯基","马修 格尔斯基","凯莉 斯特鲁曼","艾米丽 辛格","伊芙琳 梅伦","杰夫 费舍尔","史蒂夫 德雷尔","丹妮尔 克里斯滕","安娜 麦金利","布拉德 莫里茨","特拉维斯 莫里茨","克里尔 斯普雷利"};
    static string Clock24(Match m){
        int h=int.Parse(m.Groups[1].Value);
        if(h>12||h==0)return m.Value;
        if(h==12)h=0;
        if(m.Groups[3].Value=="pm")h+=12;
        return h.ToString("00")+":"+m.Groups[2].Value;
    }
    static readonly Regex PostDate=new Regex(@"(?<!\d)(\d{2}:\d{2}) (Jan|Feb|Mar|Apr|May|Jun|Jul|Aug|Sep|Oct|Nov|Dec) (\d{1,2})(?!\d)");
    static readonly string[] Months={"Jan","Feb","Mar","Apr","May","Jun","Jul","Aug","Sep","Oct","Nov","Dec"};
    static string DateAndTime(Match m) {
        int month=Array.IndexOf(Months,m.Groups[2].Value)+1;
        return month+"月"+int.Parse(m.Groups[3].Value)+"日 "+m.Groups[1].Value;
    }
    static string Format(string en) {
        // Leave raw timestamp and user IDs available to the game's sort and save code.
        if(en.IndexOf("://",StringComparison.Ordinal)>=0)return en;
        if(en.IndexOf(':')>=0 && (en.Contains("pm")||en.Contains("am")))en=Clock.Replace(en,Clock24);
        if(en.IndexOf('/')>=0 && (en.Contains("/09")||en.Contains("/08")))en=ShortDate.Replace(en,"$3.$1.$2");
        if(en.IndexOf(' ')>=0){
            if(en.IndexOf(':')>=0)en=PostDate.Replace(en,DateAndTime);
            en=en.Replace(" 张照片","张照片").Replace("安德森 老师","安德森老师");
            foreach(string name in Cast)if(en.Contains(name))en=en.Replace(name,name.Replace(" ","·"));
        }
        return en;
    }
    // The original repeats "of players" only on the first statistics row.
    // Offline rows are separate labels without a percentage.
    public static string ChoiceText(string value,bool percent) {
        if(string.IsNullOrEmpty(value))return value;
        if(percent && value.StartsWith("的玩家"))value=value.Substring(3);
        foreach(string name in new[]{"杰夫","史蒂夫"}){
            value=value.Replace("选择不插手，事关"+name+"。","没插手"+name+"的事。")
                       .Replace("选择出面干涉，事关"+name+"。","选择插手"+name+"的事。")
                       .Replace("选择分手，导火索是"+name+"。","因为"+name+"的事选择了分手。");
        }
        return percent?"的玩家都"+value:value;
    }
    // The public UI table uses numeric IDs instead of the original English text.
    // FNV-1a over UTF-16 code units, case sensitive. Includes trailing spaces.
    public static ulong LabelId(string key) {
        ulong id=14695981039346656037UL;
        unchecked { foreach(char ch in key) id=(id ^ ch)*1099511628211UL; }
        return id;
    }
    public static string Text(string en) {
        if(string.IsNullOrEmpty(en))return en;
        if(labels==null){
            labels=new Dictionary<ulong,string>();
            foreach(string ln in File.ReadAllLines(Path.Combine(Folder,"ui.tsv"))){
                int k=ln.IndexOf('\t');
                if(k<1||ln.StartsWith("id\t"))continue;
                labels[ulong.Parse(ln.Substring(0,k),System.Globalization.NumberStyles.HexNumber)]=ln.Substring(k+1).Replace("\\n","\n").Replace("\\r","\r");
            }
        }
        string zh;
        if(labels.TryGetValue(LabelId(en),out zh))return Format(zh);
        if(en.Length>=13 && en.Length<32 && en.IndexOf('\n')>=0 && en.Contains("年")){
            int last=en.LastIndexOf('\n');
            if(last>=0 && labels.TryGetValue(LabelId(en.Substring(last+1)),out zh))
                return en.Substring(0,last+1)+zh;
        }
        if(en.StartsWith("<#") && en.EndsWith("</color>") && en.Length>17 && en[8]=='>'){
            string inner=en.Substring(9,en.Length-17);
            if(labels.TryGetValue(LabelId(inner),out zh))return en.Substring(0,9)+zh+"</color>";
        }
        if(en.Length>=4 && en.Length<23 && en[0]>='0' && en[0]<='9'){
            var m=System.Text.RegularExpressions.Regex.Match(en,@"^(\d{1,2})月\s+(\d{1,2})$");
            if(m.Success)return m.Groups[1].Value+"月"+m.Groups[2].Value+"日";
        }
        return Format(en);
    }
}
