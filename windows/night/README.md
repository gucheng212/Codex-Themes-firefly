# 夜航启动器 1.2.1 · Windows

适用于 Microsoft Store 版 ChatGPT（OpenAI.Codex）和已安装「塔卫二 · 夜航」的兼容 Theme Studio。启动器由社区制作，使用客户端自带的 ChatGPT 图标。预编译程序未签名，可以检查源码后在本机编译。

## 安装

1. [下载仓库 ZIP](https://github.com/gucheng212/Codex-Themes-firefly/archive/refs/heads/main.zip) 并解压。请先按[主题说明](../../README.md#安装与还原)将 `talos-night.codex-theme` 导入兼容的 Theme Studio。
2. 在 Theme Studio 根目录运行 `node studio/scripts/theme.mjs list`，确认有 `talos-night`。需要 Node.js 22.15 或更高版本，启动器按 Windows 默认路径查找 `%ProgramFiles%\nodejs\node.exe`。管理器需要有 `platform-runtime.mjs`、`theme-core.mjs` 和 `theme.mjs`。
3. 先备份同名文件。将本目录中的 `Codex · 夜航.exe` 放到 Theme Studio 根目录，将 [共用文件](studio/scripts) 中的 `launch-night.mjs`、`start-theme.mjs`、`windows-package.mjs` 和 `StoreActivation.exe` 一并放到管理器的 `studio/scripts`，保留其他文件。若管理器有自定义改动，先合并 `start-theme.mjs`。也可以把本目录下的 `src` 一并复制到根目录，在本地构建。
4. 首次启动前保存工作并从托盘完全退出普通版客户端。双击 `Codex · 夜航.exe`。如已有使用此管理器的默认窗口，启动器会复用它。可在开始菜单或桌面创建指向该程序的「Codex · 夜航」快捷方式。

此目录仅包含夜航启动器，需配合已安装的管理器。管理器使用本机回环调试连接加载主题，请在可信设备上使用，勿暴露或转发端口。启动器不设置开机自启，不强制关闭客户端。

## 完成通知与 Skydive

版本升级后，先保存工作，从系统托盘完全退出所有 ChatGPT 实例，再从主题入口启动一次。默认窗口使用商店注册的 `OpenAI.Codex_2p2nqsd0c76g0!App`，与 Windows 完成通知共用同一入口。点击通知时，客户端负责定位会话，启动器不读取通知内容，也不修改通知设置。独立配置沿用原有启动方式。

启动时仍会核对 Skydive 所需的 Windows 程序包身份。退出码 26 表示已有客户端缺少匹配的程序包身份，27 表示无法验证或激活商店入口。请先检查商店更新以及共用文件是否齐全。

辅助程序与启动器均未签名。可在仓库的 [共用目录](studio/scripts) 中打开 PowerShell，从 [StoreActivation.cs](studio/scripts/StoreActivation.cs) 编译同名程序，替换管理器中的副本。

```powershell
& "$env:SystemRoot\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:exe /out:StoreActivation.exe StoreActivation.cs
```

## 自动修复

- 启动时读取当前用户已注册、状态正常的 OpenAI.Codex 商店包，并以版本号选取客户端路径。启动完成后复查一次。
- 检查当前用户桌面、开始菜单和任务栏快捷方式目录内已有的 `ChatGPT.lnk`、`Codex · 夜航.lnk`。只处理目标匹配的入口，保留启动参数和应用标识。不会将流萤入口改成夜航，也不会添加任务栏固定项。
- 从客户端的 `resources/icon-chatgpt.ico` 同步到 `src/ChatGPT-Official.ico`。如果官方入口已引用内容相同的稳定图标，则保留原路径。只在发生变化时通知 Windows 刷新。
- 首次修改前将原件保存在 `src/快捷方式备份`。若自动修复遇到问题，请查阅 `src/夜航快捷方式修复.log`。商店升级期间如无法确定有效路径，会保留旧快捷方式，下次启动再检查。
- 如果 Windows 以应用标识管理固定项而未提供可写的快捷方式文件，启动器不会直接改动固定数据库。

## 本地构建与检查

在已复制文件的 Theme Studio 根目录中，根据需要执行以下命令。构建使用系统自带的 .NET Framework 4.x 编译器和本机官方图标，无需 npm 依赖。

```powershell
node src/build-night.cjs
node src/build-night.cjs --test
node studio/scripts/launch-night.mjs --self-test
```

第二条命令在临时目录中使用现有开始菜单 ChatGPT 快捷方式的副本模拟升级。需要该入口的应用标识为 `com.openai.codex`。

使用 `--check` 仅检测依赖和启动条件，使用 `--repair-only` 仅修复图标和快捷方式。两种模式都不会启动客户端。可在 PowerShell 中查看退出码。

```powershell
(Start-Process -FilePath '.\Codex · 夜航.exe' -ArgumentList '--repair-only' -Wait -PassThru -WindowStyle Hidden).ExitCode
```

退出码 0 表示执行成功，24 表示有其他启动操作正在进行，25 表示商店包检测或快捷方式检查失败。还原时先停用这个启动入口，再从备份目录选择对应的 `.lnk.bak` 副本，去掉末尾的 `.bak` 后放回原处。若旧客户端目录已失效，建议直接使用系统注册的商店入口。
