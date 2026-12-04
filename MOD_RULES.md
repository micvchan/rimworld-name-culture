# 模组开发规则（本机长期有效）

用户规定，2026-12-04 起生效。

## 1. 必须带源码

- 每个 `MICVCHAN_*` / `MICV_*` 模组目录里必须有 `Source/`，含完整可编译源码与 `.csproj`。
- 上传到 Steam 工坊的内容必须包含 `Source/`，不能只放 DLL。
- 反编译产物要整理成能直接 `dotnet build` 的工程，不留缺口。

## 2. 必须上传 GitHub

- 每个模组一个仓库（或并入统一仓库），源码为主要内容。
- 仓库保持 public；`docs/` 为文档唯一源，中英成对。
- 已发布的 release 页面不改；事后更正写进 CHANGELOG 的 Archive note。
- **打 release / 上工坊必须本人拍板**，Agent 不得自行发布。

## 3. 构建与验证

- net10.0 项目用 `C:\Users\MicV\.dotnet-sdk10\dotnet.exe`，先设 `DOTNET_ROOT`。
- 修模组/补丁优先走 RimWorld MCP，不手工复制 DLL。
- 交付前给硬数据（文件字节数、编译警告数、自测通过项），不接受"应该好了"。

## 4. 现状（2026-12-04 盘点）

- 本机 MICV 系模组 38 个，其中 22 个带 `Source/`，16 个仍缺：
  `MICV_IdeoRolesFix`、`MICV_ModFixes`、`MICV_ThingClassFix`、`MICVCHAN_17Compat`、
  `MICVCHAN_AnimOffsetRaceFix`、`MICVCHAN_BatchPolicies`、`MICVCHAN_DebugFixGiddyUp`、
  `MICVCHAN_DebugFixStaticCtor`、`MICVCHAN_DiagAsm`、`MICVCHAN_IdeoRolesFix`、
  `MICVCHAN_LoadGuard`、`MICVCHAN_ModFixes`、`MICVCHAN_NivarianCurrencyFix`、
  `MICVCHAN_NivarianIconFix`、`MICVCHAN_PowerPoleLampFix`、`MICVCHAN_ThingClassFix`。
- 已达标：`MICVCHAN_ChineseNames`（名字文化），仓库 https://github.com/micvchan/rimworld-name-culture
