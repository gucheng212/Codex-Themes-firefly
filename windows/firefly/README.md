# 流萤 · 末光启动器 1.2.1｜Windows

[下载完整仓库](https://github.com/gucheng212/Codex-Themes-firefly/archive/refs/heads/main.zip) · [查看启动器源码](设计/FireflyLauncher.cs) · [查看快捷方式修复源码](设计/ChatGptLinks.cs) · [SHA-256 校验值](../../SHA256SUMS.txt)

这款非官方启动器用于 Microsoft Store 版 ChatGPT（OpenAI.Codex）。它使用默认配置打开「流萤 · 末光」，在客户端更新后检查快捷方式并同步 ChatGPT 官方图标。预编译程序未签名，可在本机从源码构建。

## 安装

需要 Windows、安装在默认位置的 Node.js 22.15 或更高版本，以及兼容的 Theme Studio。仓库内提供主题和启动器，管理器需另行安装。请使用可写的本地工作目录。

1. 解压仓库。按[主题说明](../../README.md#安装与还原)把 `firefly-afterflare.codex-theme` 导入 Theme Studio。在管理器根目录运行 `node studio/scripts/theme.mjs list`，确认列表中有 `firefly-afterflare`。
2. 启动器会在上一级目录查找名为 `塔卫二 · 晨昏线 Studio` 的管理器。按下图放置文件。复制本仓库的整个 `windows/firefly` 文件夹，保留里面的 `设计` 子目录。外层的 `firefly` 文件夹可改名为「流萤 · 末光」。
3. 先备份已有文件，再将[共用文件](../night/studio/scripts)中的 `launch-night.mjs`、`start-theme.mjs`、`windows-package.mjs` 和 `StoreActivation.exe` 一并放入管理器的 `studio/scripts`，保留其他文件。若管理器有自定义改动，先合并 `start-theme.mjs`。已安装夜航 1.2.1 的同版共用文件时可跳过。无需安装夜航主题或夜航程序。

```text
同一父目录/
├─ firefly/
│  ├─ Codex · 流萤.exe
│  └─ 设计/
│     ├─ FireflyLauncher.cs
│     ├─ ChatGptLinks.cs
│     ├─ CheckChatGptLinks.cs
│     └─ build-launcher.cjs
└─ 塔卫二 · 晨昏线 Studio/
   └─ studio/
      ├─ scripts/
      │  ├─ launch-night.mjs
      │  ├─ start-theme.mjs
      │  ├─ windows-package.mjs
      │  ├─ StoreActivation.exe
      │  ├─ platform-runtime.mjs
      │  ├─ theme-core.mjs
      │  └─ theme.mjs
      └─ themes/
         └─ firefly-afterflare/
```

首次使用前保存工作，从系统托盘完全退出原版客户端，再双击 `Codex · 流萤.exe`。已有受支持的主题窗口时，启动器会尝试复用它。可为启动器创建名为「ChatGPT」或「Codex · 流萤」的桌面快捷方式。管理器使用本机回环调试连接，请仅在可信设备上使用，勿开放调试端口。

## 完成通知与 Skydive

版本升级后，先保存工作，从系统托盘完全退出所有 ChatGPT 实例，再从主题入口启动一次。默认窗口使用商店注册的 `OpenAI.Codex_2p2nqsd0c76g0!App`，与 Windows 完成通知共用同一入口。点击通知时，客户端负责定位会话，启动器不读取通知内容，也不修改通知设置。独立配置沿用原有启动方式。

启动时仍会核对 Skydive 所需的 Windows 程序包身份。退出码 26 表示已有客户端缺少匹配的程序包身份，27 表示无法验证或激活商店入口。请先检查商店更新以及共用文件是否齐全。

辅助程序与启动器均未签名。可在仓库的 [共用目录](../night/studio/scripts) 中打开 PowerShell，从 [StoreActivation.cs](../night/studio/scripts/StoreActivation.cs) 编译同名程序，替换管理器中的副本。

```powershell
& "$env:SystemRoot\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:exe /out:StoreActivation.exe StoreActivation.cs
```

## 自动修复范围

- 启动时查询当前用户注册、状态正常的 OpenAI.Codex 商店包，选择最新可用版本。启动后再检查一次快捷方式。
- 检查桌面、开始菜单与任务栏快捷方式目录中目标匹配的 `ChatGPT.lnk` 和 `Codex · 流萤.lnk`。官方入口仍指向官方程序，流萤入口仍指向流萤启动器。保留启动参数和应用标识。不会添加开机启动项或改变任务栏固定顺序。
- 从已安装客户端读取官方图标，保存为 `设计/ChatGPT-Official.ico`。首次改写前备份到 `设计/快捷方式备份`。修复异常记录在 `设计/快捷方式修复.log`。备份和日志仅保存在本机。
- 商店升级期间若无法确认安装路径，修复会延后到下次启动。Windows 仅以应用标识记录的固定项没有可修改的快捷方式文件，启动器不会改写任务栏数据库。

## 检查和构建

在启动器所在目录打开 PowerShell。以下命令只检查依赖和窗口状态。退出码 0 表示检查通过。将参数换成 `--repair-only` 可单独运行修复。两种模式均不会打开客户端。

```powershell
(Start-Process -FilePath '.\Codex · 流萤.exe' -ArgumentList '--check' -WindowStyle Hidden -Wait -PassThru).ExitCode
```

在安装了 .NET Framework 4.x 编译器的 64 位 Windows 上，可从源码重新构建。下面的命令把输出写到 `设计` 目录，保留原来的启动器。确认后可将新程序复制到上一级，和 `设计` 文件夹并排放置。

```powershell
$pkg = Get-AppxPackage -Name OpenAI.Codex | Where-Object { $_.PackageFamilyName -eq 'OpenAI.Codex_2p2nqsd0c76g0' -and $_.SignatureKind -eq 'Store' -and $_.Status -eq 'Ok' } | Sort-Object { [version]$_.Version } -Descending | Select-Object -First 1
node 设计/build-launcher.cjs (Join-Path $pkg.InstallLocation 'app') --stage
```

[修复测试](设计/CheckChatGptLinks.cs)使用开始菜单中带有 `com.openai.codex` 标识的 ChatGPT 快捷方式副本，在临时目录模拟版本升级、图标损坏和重复启动。运行测试需要本机已有该快捷方式。

```powershell
& "$env:SystemRoot\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:exe /codepage:65001 /out:设计\CheckChatGptLinks.exe 设计\CheckChatGptLinks.cs 设计\ChatGptLinks.cs
if ($LASTEXITCODE -eq 0) { & '.\设计\CheckChatGptLinks.exe' }
```
