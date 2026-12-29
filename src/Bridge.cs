using System;
public static class BridgeZH{
    public static Action<object> glyphs;
    public static Func<string,string> labels;
    public static void Font(object t){if(glyphs!=null) glyphs(t);}
    public static string Text(string value){return labels!=null?labels(value):value;}
}
