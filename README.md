# 依神姐妹皮肤（SkinYorigami）

《杀戮尖塔 2》Mod：把「亡灵契约师 / 奥斯提」替换为东方 Project 的依神姐妹——**依神女苑 & 依神紫苑**的皮肤。

## 功能

- 角色选择界面背景、头像与角色图标替换
- 战斗立绘动画（女苑 / 紫苑）与卡牌手部贴图替换
- 中文文本替换：亡灵契约师 → 依神女苑，奥斯提 → 紫苑
- 基于 Harmony 的运行时 Patch，不影响游戏原版玩法

## 构建

需要 .NET SDK 与已安装的《杀戮尖塔 2》。游戏目录默认为
`D:\SteamLibrary\steamapps\common\Slay the Spire 2`，可通过 `-p:Sts2Dir=...` 覆盖：

```powershell
dotnet build SkinYorigami.csproj
```

构建成功后，`SkinYorigami.dll` 与 `SkinYorigami.json` 会自动复制到游戏安装目录下的 `mods\SkinYorigami`。
在 Godot 4.5（C#）中使用 `export_presets.cfg` 的预设即可导出 `.pck`。

## 项目结构

- `Entry.cs` — Mod 入口，注册 Harmony Patch
- `scripts/` — 角色选择、手部贴图、立绘动画、文本替换等 Patch 与控制器
- `SkinYorigami/` — 图片、场景、着色器与中文本地化资源
