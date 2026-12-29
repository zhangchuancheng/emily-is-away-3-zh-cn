# Emily is Away <3 简体中文补丁

适用于 [Steam 的 Emily is Away <3](https://store.steampowered.com/app/978460/) Windows 版，已测试 Build 6577518。非官方汉化，需自行拥有并安装原作。本仓库不含游戏本体、原版程序集、音乐或存档。

**[下载中文补丁 ZIP](https://github.com/zhangchuancheng/emily-is-away-3-zh-cn/archive/refs/heads/main.zip)**

## 安装和启动

1. 先用 Steam 安装游戏，退出游戏，保持 Steam 登录。
2. 将 ZIP 完整解压到一个独立、可写的文件夹，预留约 150 MB 空间。不要放进游戏目录，也不要在压缩包内运行。
3. 双击 `Install.cmd`。安装工具会自动查找 Steam 库。如果没找到，请按提示粘贴包含 `Emily3.exe` 的文件夹路径。也可以将游戏文件夹拖到 `Install.cmd` 上。
4. 安装完成后，双击 `Play.cmd` 启动中文版。以后直接运行 `Play.cmd` 即可。

安装工具调用 Windows 自带的 .NET Framework 4 系列编译器，在本地创建独立的 `play` 目录。安装过程无需下载其他组件，不会改动 Steam 目录里的游戏。通过 Steam 库直接启动仍为原版。

## 存档和更新

中文版存档在补丁目录的 `saves` 文件夹中，与原版分开。首次游玩后请自行备份。更新时将新版解压到新目录，安装好后，在游戏关闭时将旧版 `saves` 复制过去。请先备份目标目录已有的进度。

遇到“已有 play 目录”时，可以直接运行 `Play.cmd`。需要重装时，先移走原来的 `play`。如果提示版本不匹配，请确认选择了未经其他补丁修改的原版目录。卸载时先保留 `saves`，再移除补丁文件夹。

## 翻译范围

覆盖五章的对白、回复选项、动态、留言、日志、相册说明、测验、活动、菜单和故事线统计。开场表情包、跳过动画、回忆日期、活动日历和农场按钮也有中文显示。歌名、乐队名、部分品牌、账号及隐藏谜题需要的字母保留原文。

已用独立测试存档检查注册、聊天收发、重启读档和两条主线各章开场，未逐一通关所有分支与结局。发现漏译或文字遮挡时，欢迎在 [Issues](https://github.com/zhangchuancheng/emily-is-away-3-zh-cn/issues) 提供章节、角色和截图，请先遮住个人信息。

## 仓库内容

- `data/map.tsv` 按方法编号和指令偏移记录 29,541 处中文替换。文件无表头，部分行尾空格用于拼接文本。
- `data/ui.tsv` 用 785 个界面编号匹配中文，编号计算见 `src/Lang.cs` 中的 `LabelId`。
- `src` 包含安装、文本替换、字体回退和图片中文字的显示代码。
- `data/fonts` 包含由 Noto Sans SC 制作的字形图集及 [SIL OFL 1.1 许可](data/fonts/NotoSansSC-OFL.txt)。
- `lib` 包含 [Mono.Cecil 0.11.6](https://www.nuget.org/packages/Mono.Cecil/0.11.6) 的 net40 程序集及 [MIT 许可](lib/Mono.Cecil-LICENSE.txt)。

游戏及其相关素材归原权利人所有。本项目与游戏开发者及发行商无隶属关系。
