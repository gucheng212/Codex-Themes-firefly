# Codex Themes  ·  夜航与末光

两款适合 Codex 桌面端的非官方深色主题。**夜航**让天光沿着塔卫二的地平线移动，**末光**把流萤的银发与青绿光翼留在阅读区右侧。

| 主题 | 背景 | 完整主题包 | 仅原生配色 |
| --- | --- | --- | --- |
| 塔卫二 · 夜航 | 28 秒无声循环 · 1280 × 720 | [下载夜航](https://github.com/gucheng212/Codex-Themes-firefly/raw/refs/heads/main/talos-night.codex-theme) | [Nord · 冰蓝](talos-night.txt) |
| 流萤 · 末光 | 静态立绘 · 窄屏渐隐 | [下载末光](https://github.com/gucheng212/Codex-Themes-firefly/raw/refs/heads/main/firefly-afterflare.codex-theme) | [Tokyo Night · 萤绿](firefly-afterflare.txt) |

[下载完整合集](https://github.com/gucheng212/Codex-Themes-firefly/archive/refs/heads/main.zip) · [安装与还原](#安装与还原) · [文件校验](SHA256SUMS.txt)

## Windows 启动器 1.2.1 · 修复通知打开普通窗口的问题

[流萤](windows/firefly/README.md)和[夜航](windows/night/README.md)改用与系统通知一致的商店应用入口。主题窗口已打开时，点击 Codex 完成通知可复用这个窗口，由客户端跳转到对应会话。继续检查 Skydive 所需的程序包身份，保留官方图标与快捷方式修复。

**升级方法**　[下载完整合集](https://github.com/gucheng212/Codex-Themes-firefly/archive/refs/heads/main.zip)，备份现有启动器和共用文件。保存工作，从托盘完全退出 ChatGPT，然后更新所用的启动器，把[共用目录](windows/night/studio/scripts)中的 `launch-night.mjs`、`start-theme.mjs`、`windows-package.mjs` 和 `StoreActivation.exe` 一并放入管理器的 `studio/scripts`。双击主题入口重新启动。已安装两款主题时只需更新一份共用文件。无需重新导入主题包。

仅替换启动器或下载主题包不会更新共用文件。管理器需另行安装，若改过 `start-theme.mjs`，请先对照合并。测试环境为 Windows 商店版 OpenAI.Codex 26.1215.9514.0 与本项目适配的 Theme Studio 5.3.0。

## 塔卫二 · 夜航

**[Windows 夜航启动器及源码](windows/night/README.md)**　启动时检测当前用户安装的 ChatGPT 商店版本，自动修复旧版路径，同步官方原版图标。启动完成后复查快捷方式。需搭配已导入夜航的兼容 Theme Studio 使用。启动器与主题包分别更新。

深空蓝底色，冰蓝标题和暖杏高光。两侧轨道围绕对话区展开，正文区域加深以保持阅读对比度。

**2026-12-14 · 后台自动暂停**　窗口最小化或失去焦点时，夜航会切换到静帧。窗口重新可见并获得焦点后，背景恢复循环播放。手动暂停、关闭动态背景或开启系统减弱动效时，切回前台仍保持静止。动态 WebP 恢复时可能从不同的画面开始。

此功能依赖管理器在窗口失焦或隐藏时设置 `data-orbit-sleep`。主题包保留 5.3.0 版本号以兼容现有管理器。已安装旧版的用户可先备份自定义样式，再导入新版夜航包并重新应用。

![夜航对话预览](talos-night.png)

## 流萤 · 末光

银白正文配薄荷绿，淡紫花丛与光翼从左下角延伸。对话页降低立绘亮度，代码块保留独立的深色底。

**[Windows 流萤启动器及源码](windows/firefly/README.md)**　使用默认配置启动末光，自动修复客户端升级后失效的快捷方式，并同步 ChatGPT 官方图标。需要兼容的 Theme Studio。请按说明保留启动器旁边的「设计」文件夹。

**1.0.2 · 2026-12-17**　侧栏和标签页用左侧薄荷绿细线标记选中项，右侧留给原生按钮，避免蝶翼与图标重叠。正文标题前的蝶翼仍然保留。

**1.0.1 · 2026-12-15**　移除了「正在思考」「正在创建提交内容」等状态文字及图标背后的深色底块，让立绘自然透出。已安装旧版的用户可重新导入末光主题包并应用。

![末光对话预览](firefly-afterflare.png)

以上为离线示例截图。预览页的导航按钮和示例对话仅用于展示，客户端版本、窗口尺寸以及管理器设置会影响实际效果。

## 安装与还原

### 已有兼容的 Theme Studio

下载所需的 `.codex-theme` 文件，使用 Theme Studio 导入，选择深色外观后在主题菜单中切换。若浏览器打开了文件内容，可使用「另存为」并保留原扩展名。夜航的暂停、静帧与控制面板功能取决于管理器版本。

### 首次使用完整主题

本仓库提供两款主题资源，以及可选的 Windows 夜航、流萤启动器及源码。完整背景需要支持 `.codex-theme` 的第三方 Theme Studio，可参考[归航项目](https://github.com/castlale/guihang-codex-theme)中的安装说明。每个主题包都已包含所需背景图片。

如使用带有 `studio/scripts/import-theme.mjs` 的兼容版本，可将两个主题包放在该项目根目录，在该目录执行以下导入命令。

```sh
node studio/scripts/import-theme.mjs --input talos-night.codex-theme
node studio/scripts/import-theme.mjs --input firefly-afterflare.codex-theme
node studio/scripts/theme.mjs list
```

在管理器中选择「塔卫二 · 夜航」或「流萤 · 末光」。需要还原时使用管理器的恢复原生外观功能，完全退出客户端后从原版入口启动。手动导入的原生配色需在外观设置中单独切回。

### 只使用原生配色

打开表格中的配色文件，复制以 `codex-theme-v1:` 开头的整行，在支持配色导入的 Codex 外观设置中粘贴。原生配色只调整颜色和字体，不包含背景和界面装饰。

## 素材与致谢

- 制作与测试参考了 [castlale/guihang-codex-theme](https://github.com/castlale/guihang-codex-theme/tree/c3500a3275a0280903ea35715b91bff4b92b3286) 的 Theme Studio 5.3.0。保留[原 MIT 许可](THIRD-PARTY-NOTICES.txt)。
- 夜航的背景取自《明日方舟：终末地》佩丽卡与塔卫二视频素材，主题包内使用无声 WebP 循环。
- 末光参考《崩坏：星穹铁道》[无名太空狂想「流萤•末光」](https://www.bilibili.com/video/BV1DACxzEEy1/)及 [TapTap 立绘图文](https://www.taptap.cn/moment/880842739590105385?group_id=311675)。
- 本项目为非官方主题。游戏角色、图像、视频及商标归各自权利人所有，第三方代码许可不涵盖这些素材。
