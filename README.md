# Emily is Away <3 简体中文补丁

**[下载 v1.0.0 中文补丁 ZIP](https://github.com/zhangchuancheng/emily-is-away-3-zh-cn/releases/download/v1.0.0/emily-is-away-3-zh-cn-v1.0.0.zip)**　·　[版本记录](https://github.com/zhangchuancheng/emily-is-away-3-zh-cn/releases)　·　[校验文件](https://github.com/zhangchuancheng/emily-is-away-3-zh-cn/releases/download/v1.0.0/emily-is-away-3-zh-cn-v1.0.0.zip.sha256)　·　[反馈问题](https://github.com/zhangchuancheng/emily-is-away-3-zh-cn/issues/new?template=feedback.md)

[Emily is Away <3](https://store.steampowered.com/app/978460/)　·　Steam · Windows · Build 6577518　·　补丁所在盘建议留出 150 MB

五章聊天、回复选项与 Facenook 动态均有中文。用独立的中文版目录和存档，随时可以从 Steam 回到原版。

![第一章 · 聊天与回复选项](screenshots/chat.png)

## 安装与启动

补丁需要本机已安装的游戏。请下载上方 ZIP，完整解压后再操作。

1. 用 Steam 安装原版，退出游戏并保持 Steam 登录。完整解压补丁到独立、可写的文件夹，放在游戏目录以外。
2. 双击 **Install.cmd**。找不到游戏时，粘贴包含 `Emily3.exe` 的文件夹路径，或将游戏文件夹拖到脚本上。
3. 看到「安装完成」后双击 **Play.cmd**，以后也用它启动。游戏开头的「安装向导」属于剧情，点击「下一步」即可继续。
4. 聊天时按数字选择回复，敲字母键逐字输入，再按回车发送。右上角齿轮里的「文字辅助」可以自动输入。

## 本版更新

**v1.0.0**　首次提供带版本号的玩家安装包、独立中文说明和 SHA-256 校验文件。汉化内容沿用此前的仓库版，已安装的玩家无需重装。

## 游戏内实测截图

![剧情开场的安装向导](screenshots/setup.png)

| 第二章 · 动态与活动 | 农场商店与物品 |
|:---:|:---:|
| ![第二章 · 动态与活动](screenshots/feed.png) | ![农场商店与物品](screenshots/farm.png) |

<details>
<summary>查看故事线统计（含部分选择）</summary>

![故事线统计（含部分选择）](screenshots/story.png)

</details>

## 汉化范围

覆盖五章对白和选项、动态、留言、日志、相册说明、测验、活动、菜单和故事线统计。开场梗图、跳过动画、回忆日期、活动日历和农场按钮也有中文。歌名、乐队名、部分品牌、账号和隐藏谜题所需字母保留原文。

## 存档、更新与卸载

- 中文版存档在补丁根目录的 `saves`，与 `play` 同级，和 Steam 原版分开。首次游玩后请备份，云同步未经验证。
- 更新时关闭游戏，把新版解压到新目录，完成安装，再把旧版 saves 复制过去。先备份目标位置已有的进度。
- 直接从 Steam 启动仍为原版。卸载时先保留 saves，再移除解压出的补丁目录。

## 常见问题

**提示已有 play？** 已安装时直接双击 Play.cmd。需要重新安装时，先备份 saves，移走旧的 play，再运行 Install.cmd。

**版本不匹配？** 请选择 Steam「管理 → 浏览本地文件」打开的原版目录，不能选择以前生成的中文版。

**提示缺少编译器？** 安装器依赖 Windows 的 .NET Framework 4 系列编译器。请检查系统组件，并确认补丁已完整解压。

**如何校验下载包？** 同时下载 ZIP 和同名的 `.sha256` 文件。在下载目录打开 PowerShell，运行 `Get-FileHash -Algorithm SHA256 .\emily-is-away-3-zh-cn-v1.0.0.zip`，核对输出与校验文件中的 64 位值。若不一致，请重新下载。

## 测试与反馈

用独立测试存档验证开场、注册、聊天收发、重启读档，以及艾米丽和伊芙琳两条路线第二至第五章的开场。抽查了动态、问卷、活动、农场和故事线统计，部分页面由测试脚本触发。未逐一通关所有分支与结局。

欢迎在 [Issues](https://github.com/zhangchuancheng/emily-is-away-3-zh-cn/issues) 提交[问题反馈](https://github.com/zhangchuancheng/emily-is-away-3-zh-cn/issues/new?template=feedback.md)。请附上补丁版本、游戏 Build、章节、路线、页面及操作步骤，有报错时请保留原文。截图请遮住个人信息，涉及剧情请在标题标记剧透。

## 制作与授权

[src](src/) 包含安装、文本替换、字体回退和图片文字显示代码。`data/map.tsv` 记录 29,541 处文本替换，部分行末空格用于拼接。`data/ui.tsv` 使用 785 个界面编号。字形图集使用 [Noto Sans SC](data/fonts/NotoSansSC-OFL.txt)。安装器使用 [Mono.Cecil 0.11.6](https://www.nuget.org/packages/Mono.Cecil/0.11.6) 的 net40 程序集，见 [MIT 许可](lib/Mono.Cecil-LICENSE.txt)。

本项目为非官方玩家汉化，需自行拥有游戏。补丁不含游戏本体。原作及相关素材归各自权利人所有。详见[使用与授权说明](LICENSE.md)。
