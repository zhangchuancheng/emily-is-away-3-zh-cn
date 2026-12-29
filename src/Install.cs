using System;
using System.IO;
using System.Text;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Security.Cryptography;
using Microsoft.Win32;
using System.Collections.Generic;

internal static class Install {
    const string Tmp = "TextMeshPro-2017.3-1.0.56-Runtime.dll";
    const string Managed = @"Emily3_Data\Managed";
    const string Game = "Emily3.exe";

    static string FindGame() {
        var steam = Registry.GetValue(@"HKEY_CURRENT_USER\Software\Valve\Steam", "SteamPath", null) as string;
        if (String.IsNullOrEmpty(steam)) return null;
        var roots = new List<string> { steam };
        string config = Path.Combine(steam, @"steamapps\libraryfolders.vdf");
        if (File.Exists(config)) {
            foreach (var line in File.ReadAllLines(config)) {
                var match = Regex.Match(line, "^\\s*\"path\"\\s+\"([^\"]+)\"", RegexOptions.IgnoreCase);
                if (match.Success) roots.Add(match.Groups[1].Value.Replace(@"\\", @"\"));
            }
        }
        foreach (var root in roots) {
            var folder = Path.Combine(root, @"steamapps\common\Emily is Away 3");
            if (File.Exists(Path.Combine(folder, Game))) return folder;
        }
        return null;
    }

    static void Verify(string path, string expected) {
        using (var file = File.OpenRead(path))
        using (var sha = SHA256.Create()) {
            if (BitConverter.ToString(sha.ComputeHash(file)).Replace("-", "") != expected)
                throw new IOException("文件版本不匹配，请核对游戏版本及补丁是否完整。\n" + path);
        }
    }

    static void CopyTree(string source, string dest) {
        if ((File.GetAttributes(source) & FileAttributes.ReparsePoint) != 0)
            throw new IOException("请使用实际文件夹路径，检测到目录链接 " + source);
        Directory.CreateDirectory(dest);
        foreach (string file in Directory.GetFiles(source))
            File.Copy(file, Path.Combine(dest, Path.GetFileName(file)));
        foreach (string dir in Directory.GetDirectories(source))
            CopyTree(dir, Path.Combine(dest, Path.GetFileName(dir)));
    }

    static void Compile(string name, string refs, string sources) {
        string csc = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows),
                                  @"Microsoft.NET\Framework\v4.0.30319\csc.exe");
        string options = "/codepage:65001 /noconfig /nologo /nostdlib /target:library /optimize+ /out:\"" +
                         name + "\" " + refs + " " + sources;
        var start = new ProcessStartInfo(csc, options) { UseShellExecute = false };
        using (var p = Process.Start(start)) {
            p.WaitForExit();
            if (p.ExitCode != 0) throw new Exception("无法编译中文显示模块。");
        }
    }

    static void Build(string source) {
        string here = Path.GetFullPath(".").TrimEnd('\\') + @"\";
        string original = Path.GetFullPath(source.Trim().Trim('"')).TrimEnd('\\') + @"\";
        if (here.StartsWith(original, StringComparison.OrdinalIgnoreCase) ||
            original.StartsWith(here, StringComparison.OrdinalIgnoreCase))
            throw new IOException("补丁与游戏需要放在两个独立文件夹。");
        if (Directory.Exists("play") || File.Exists("play"))
            throw new IOException("已有 play 目录或同名文件。可直接运行 Play.cmd，重新安装请先移走旧 play。");
        if (!File.Exists(Path.Combine(original, Game)))
            throw new IOException("找不到 Emily3.exe，请提供 Steam 游戏目录。");
        string ma = Path.Combine(original, Managed);
        Console.WriteLine("正在核对 Steam 游戏文件\n" + original);
        Verify(Path.Combine(ma, "Assembly-CSharp.dll"), "F35EF24F2097B7223F04FF81CC256C1665F9DFC15C9B602F731A066345284BF4");
        Verify(Path.Combine(ma, Tmp), "EBAA0BD47584DF282D6EAEFB1B667937A3455D2BE17650781FE088FA5E206FAE");
        Verify(@"data\fonts\han-00.sdf", "F71F95E68E11A90387EA9A572312FDBCFC4C3FD64C94278D40F4060D0CE90EB7");
        if (File.ReadAllLines(@"data\ui.tsv").Length != 786) throw new IOException("界面译表不完整。");
        string stage = Path.GetFullPath(Path.Combine("build", "stage-" + Guid.NewGuid().ToString("N")));
        string output = Path.Combine(stage, Managed);
        Console.WriteLine("正在创建独立的中文版游戏目录…");
        Directory.CreateDirectory(stage);
        foreach (var dir in new [] {"Emily3_Data", "Mono"})
            CopyTree(Path.Combine(original, dir), Path.Combine(stage, dir));
        foreach (var file in new [] {Game, "UnityPlayer.dll", "UnityCrashHandler32.exe"})
            File.Copy(Path.Combine(original, file), Path.Combine(stage, file));
        string refs = "/r:\"" + Path.Combine(ma, "mscorlib.dll") + "\" /r:\"" + Path.Combine(ma, "System.Core.dll") + "\"";
        string bridge = Path.Combine(output, "BridgeZH.dll");
        Compile(bridge, refs, @"src\Bridge.cs");
        foreach (var file in new [] {"System.dll", "UnityEngine.dll", "UnityEngine.CoreModule.dll",
            "UnityEngine.UI.dll", "UnityEngine.UIModule.dll", "UnityEngine.TextRenderingModule.dll",
            "UnityEngine.TextCoreModule.dll", "UnityEngine.IMGUIModule.dll", "UnityEngine.AudioModule.dll",
            "UnityEngine.ScreenCaptureModule.dll", Tmp}) refs += " /r:\"" + Path.Combine(ma, file) + "\"";
        Compile(Path.Combine(output, "FacenookZH.dll"), refs + " /r:\"" + bridge + "\"",
                @"src\Lang.cs src\TmpFont.cs src\CanvasZH.cs");
        Patch.Apply(ma, output);
        CopyTree(@"data\fonts", Path.Combine(stage, @"zh\fonts"));
        File.Copy(@"data\ui.tsv", Path.Combine(stage, @"zh\ui.tsv"));
        File.WriteAllText(Path.Combine(stage, "steam_appid.txt"), "978460", Encoding.ASCII);
        Directory.Move(stage, Path.GetFullPath("play"));
        Console.WriteLine("安装完成。保持 Steam 登录，双击 Play.cmd 开始游戏。");
    }

    public static int Main(string[] args) {
        try {
            Console.OutputEncoding = new UTF8Encoding(false);
            string source = args.Length > 0 ? args[0] : null;
            if (String.IsNullOrWhiteSpace(source)) source = FindGame();
            if (String.IsNullOrWhiteSpace(source)) {
                Console.WriteLine("未自动找到游戏。请粘贴 Emily3.exe 所在的完整目录，按回车确认。");
                source = Console.ReadLine();
            }
            if (String.IsNullOrWhiteSpace(source)) return 1;
            Build(source);
            return 0;
        } catch (Exception error) {
            Console.Error.WriteLine("未完成安装。\n" + error.Message);
            return 1;
        }
    }
}
