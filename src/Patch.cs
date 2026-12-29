using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using Mono.Cecil;
using Mono.Cecil.Cil;
class Patch {
    static void Hook(MethodDefinition fn, params Instruction[] seq){
        var il=fn.Body.GetILProcessor();var entry=fn.Body.Instructions[0];
        foreach (var i in seq) il.InsertBefore(entry,i);
    }
    static MethodReference Ref(ModuleDefinition m,TypeDefinition t,string name){
        return m.ImportReference(t.Methods.Single(x=>x.Name==name));
    }
    public static void Apply(string managed, string output){
        var lib=ModuleDefinition.ReadModule(Path.Combine(output,"FacenookZH.dll"));
        var zh=lib.GetType("FacenookZH");
        var bridge=ModuleDefinition.ReadModule(Path.Combine(output,"BridgeZH.dll"));
        var br=bridge.GetType("BridgeZH"); const string tmpfile="TextMeshPro-2017.3-1.0.56-Runtime.dll";
        var tmp=ModuleDefinition.ReadModule(Path.Combine(managed,tmpfile));
        foreach(var fn in tmp.GetType("TMPro.TMP_Text").Methods.Where(x=>x.Name=="StringToCharArray" && x.Parameters.Count==2))
            Hook(fn,Instruction.Create(OpCodes.Ldarg_1),Instruction.Create(OpCodes.Call,Ref(tmp,br,"Text")),Instruction.Create(OpCodes.Starg_S,fn.Parameters[0]));
        Hook(tmp.GetType("TMPro.TextMeshProUGUI").Methods.Single(x=>x.Name=="SetArraySizes"),Instruction.Create(OpCodes.Ldarg_0),Instruction.Create(OpCodes.Call,Ref(tmp,br,"Font")));
        tmp.Write(Path.Combine(output,tmpfile));
        var table=new Dictionary<string,string>();
        foreach(string line in File.ReadAllLines("data/map.tsv")){
            var a=line.Split('\t');table.Add(a[0]+":"+a[1],a[2].Replace("\\n","\n").Replace("\\r","\r").Replace("\\t","\t").Replace("\\\\","\\"));
        }
        int replaced=0,saves=0;
        var m=ModuleDefinition.ReadModule(Path.Combine(managed,"Assembly-CSharp.dll"));
        var save=Ref(m,zh,"SavePath");
        foreach(var t in m.GetTypes())foreach(var fn in t.Methods.Where(x=>x.HasBody)){
            foreach(var ins in fn.Body.Instructions.ToArray()){
                if(ins.OpCode==OpCodes.Ldfld){
                    var fld=ins.Operand as FieldReference;
                    var type=fld.DeclaringType.Name;
                    if(fld.FieldType.FullName=="System.String" && ((type=="FBPhotoObject" && fld.Name=="caption") ||
                        (type=="FBAdvertObject" && (fld.Name=="title" || fld.Name=="caption")) ||
                        (type=="FBSecretObject" && fld.Name.StartsWith("secret")))){
                        fn.Body.GetILProcessor().InsertAfter(ins,Instruction.Create(OpCodes.Call,Ref(m,zh,"Text")));
                    }
                }
                if(ins.OpCode==OpCodes.Ldstr){
                    string to;
                    if(table.TryGetValue(fn.MetadataToken.ToInt32()+":"+ins.Offset,out to)){
                        ins.Operand=to;replaced++;
                    }
                    if(t.Name=="SplashScreenManager"&&(string)ins.Operand=="FirstLoad")
                        ins.Operand="ZHFirstLoad";
                }else if(ins.OpCode==OpCodes.Call&&ins.Operand.ToString().Contains("UnityEngine.Application::get_persistentDataPath()")){
                    ins.Operand=save;saves++;
                }
            }
            if(t.Name=="FBStatisticsChoiceRow" && fn.Name=="SetUpNodes"){
                var il=fn.Body.GetILProcessor();
                foreach(var key in new[]{"simpleText","complexText"}){
                    var field=fn.Body.Instructions.Single(i=>i.OpCode==OpCodes.Ldfld && ((FieldReference)i.Operand).Name==key);
                    var write=fn.Body.Instructions.SkipWhile(i=>i!=field).First(i=>i.OpCode==OpCodes.Callvirt && ((MethodReference)i.Operand).Name=="set_text");
                    il.InsertBefore(write,Instruction.Create(key=="complexText"?OpCodes.Ldc_I4_1:OpCodes.Ldc_I4_0));
                    il.InsertBefore(write,Instruction.Create(OpCodes.Call,Ref(m,zh,"ChoiceText")));
                }
            }
            bool page=(t.Name=="FBCurrentWebpage" && fn.Name=="SetUp") ||
                      (t.Name=="FBIntroReactionBar" && fn.Name=="DidPressReaction") ||
                      (t.Name=="FBNewsFeedEventRow" && fn.Name=="SetUp") ||
                      (t.Name=="FBSecretFarmCanvas" && (fn.Name=="Start" || fn.Name=="DidPressShopButton")) ||
                      (t.Name=="FBSecretAppWebpage" && fn.Name=="SetUp");
            if(page) {
                var il=fn.Body.GetILProcessor();
                foreach(var end in fn.Body.Instructions.Where(x=>x.OpCode==OpCodes.Ret).ToArray()){
                    end.OpCode=OpCodes.Ldarg_0;
                    var call=Instruction.Create(OpCodes.Call,Ref(m,lib.GetType("CanvasZH"),"Localize"));
                    il.InsertAfter(end,call);il.InsertAfter(call,Instruction.Create(OpCodes.Ret));
                }
            }
            if(t.Name.EndsWith("LinkButton") && fn.Name=="SetText" && fn.Parameters.Count==1 && fn.Parameters[0].ParameterType.FullName=="System.String")
                Hook(fn,Instruction.Create(OpCodes.Ldarg_1),Instruction.Create(OpCodes.Call,Ref(m,zh,"Text")),Instruction.Create(OpCodes.Starg_S,fn.Parameters[0]));
            if(t.Name=="TheGameManager"&&fn.Name=="Awake") Hook(fn,Instruction.Create(OpCodes.Call,Ref(m,zh,"Boot")));
        }
        Console.WriteLine("已替换 {0} / {1} 处脚本文本。",replaced,table.Count);
        if(replaced!=table.Count || replaced!=29541 || saves!=4)throw new Exception("补丁与游戏不匹配。");
        m.Write(Path.Combine(output,"Assembly-CSharp.dll"));
        // Release file handles before the installer renames the staging folder on Windows.
        m.Dispose();
        tmp.Dispose();
        lib.Dispose();
        bridge.Dispose();
    }
}
