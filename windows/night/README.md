# 夜航启动器 1.2.0 · Windows

适用于 Microsoft Store 版 ChatGPT（OpenAI.Codex）和已安装「塔卫二 · 夜航」的兼容 Theme Studio。启动器由社区制作，使用客户端自带的 ChatGPT 图标。预编译程序未签名，可以检查源码后在本机编译。

## 安装

1. [下载仓库 ZIP](https://github.com/gucheng212/Codex-Themes-firefly/archive/refs/heads/main.zip) 并解压。请先按[主题说明](../../README.md#安装与还原)将 `talos-night.codex-theme` 导入兼容的 Theme Studio。
2. 在 Theme Studio 根目录运行 `node studio/scripts/theme.mjs list`，确认有 `talos-night`。需要 Node.js 22.15 或更高版本，启动器按 Windows 默认路径查找 `%ProgramFiles%\nodejs\node.exe`。管理器需要有 `platform-runtime.mjs`、`theme-core.mjs` 和 `theme.mjs`。
3. 先备份同名文件。将本目录中的 `Codex · 夜航.exe` 放到 Theme Studio 根目录，将 [共用脚本](studio/scripts) 中的 `launch-night.mjs`、`start-theme.mjs`、`windows-package.mjs` 一并放到管理器的 `studio/scripts`，保留其他文件。若管理器有自定义改动，先合并 `start-theme.mjs`。也可以把本目录下的 `src` 一并复制到根目录，在本地构建。
4. 首次启动前保存工作并从托盘完全退出普通版客户端。双击 `Codex · 夜航.exe`。如已有使用此管理器的默认窗口，启动器会复用它。可在开始菜单或桌面创建指向该程序的「Codex · 夜航」快捷方式。

此目录仅包含夜航启动器，需配合已安装的管理器。管理器使用本机回环调试连接加载主题，请在可信设备上使用，勿暴露或转发端口。启动器不设置开机自启，不强制关闭客户端。

## Skydive

1.2.0 通过商店程序包的 `chatgpt-desktop.exe` 入口启动，传递主题需要的本机连接参数，并检查主进程的程序包身份。升级后需要从托盘完全退出旧进程一次，再从夜航入口启动。正常启动时退出码 26 表示已有进程缺少匹配的程序包身份，27 表示无法确认入口或进程身份。遇到后者请检查商店版 ChatGPT 是否已完成更新。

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

