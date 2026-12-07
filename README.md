# FlotsamForager

The "Ultimate Planet Makeover" update scattered **small celestial bodies** through the galaxy: derelict freighters,
space stations, meteorites, black monoliths, cosmic messages and a Dark Fog communicator. Flying close to one
collects **decorations** for your planets. They're hard to find: the game only shows one once you're nearly on top of
it. FlotsamForager lists **every one of them**, tells you which you've found, how far away they are and when they're
ready to collect again, and sets any of them as your **navigation target** with one click, just like a planet or a
star.

**Shortcut: Left Ctrl + Left Shift + N** opens and closes the window. It can be changed in the config
(`Keys.OpenWindow`).

**中文：** 支持游戏的全部语言（跟随游戏语言自动切换，缺省为英文），见下方 [中文说明](#中文说明)。中文由 AI 语言模型生成，作者不懂中文。

## Features

- **Every target in the galaxy,** nearest first: the object, whether you've **found** it (or only **detected** it),
  its **distance**, the **nearest star**, and whether it's **ready to collect** or how long until it is.
- **Found vs not found:** "Found X of Y" at the top, and a filter for not found / found / ready to collect.
- **Filter by kind** (freighters, stations, meteorites, monoliths, messages...). With a kind picked, the window shows
  what each collection gives and its cooldown.
- **Go / Target:** makes the object your navigation target. You get the game's own arrow on screen and the marker on
  the star map, exactly as when you click a planet or a star. It works for objects you haven't detected yet, too.
  **Clear** removes the target.
- **Star map option:** a tick box switches the game's star-map display to show **all detected** small celestial
  bodies instead of only those near you (the game's own "small celestial body display mode" button, which is hidden
  while a star or planet panel is open).
- **Every language the game offers** (English, Simplified Chinese, French, German, Japanese, Korean, Spanish,
  Russian), following the game's language, with English as the fallback. Everything but English was written by an
  AI language model, best effort; corrections are very welcome.

## Install

Install from Thunderstore with **r2modman** (or the Thunderstore app). BepInEx is installed with it automatically.

To install by hand, copy `FlotsamForager.dll` to `BepInEx/plugins/FlotsamForager/`. You also need BepInEx 5.

## How collecting works (the game's rules)

- The game **detects** an object when you fly toward it through space within about 1 light year, and you **find** it
  when you come within 1 AU. You **collect** by flying within 500 m.
- You can collect from the same object again after its **cooldown**: 30 minutes for most kinds, 60 or 120 minutes for
  some. Pick a kind in the window to see its rule; each row shows the time left.
- The decorations you collect belong to that save.

FlotsamForager only reads this state and sets your navigation target. It doesn't find, collect or change anything
itself: you still fly there.

## Config

`BepInEx/config/buffylvr.dsp.flotsamforager.cfg`:

- `Keys.OpenWindow` (Left Ctrl + Left Shift + N)
- `UI.Scale`: window size, 0.5 to 3
- `UI.Kind`, `UI.Status`: the window's filters (set from the window)

## 中文说明

“终极星球改造”更新在银河中放置了 **小天体**：废弃货船、空间站、陨石、黑色方碑、宇宙信息和黑雾通讯器。靠近它们可以收集 **装饰物**。游戏只在你几乎到达时才显示它们。FlotsamForager 列出 **所有小天体**：是否已发现、距离、最近的恒星，以及何时可以再次收集；一键即可把任意一个设为 **导航目标**，和点击星球或恒星一样。

- **快捷键：左 Ctrl + 左 Shift + N** 打开或关闭窗口。
- **筛选：** 按种类、未发现 / 已发现 / 可收集筛选；顶部显示“已发现 X / Y”。
- **前往 / 目标：** 设为导航目标，显示游戏自身的指示箭头和星图标记，未探测到的天体也可以。**清除** 取消目标。
- **星图选项：** 勾选后星图显示所有已探测的小天体。
- 本模组只读取状态并设置导航目标，不会自动发现或收集任何东西。
