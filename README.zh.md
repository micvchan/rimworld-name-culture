# 名字文化（RimWorld 1.7）

每个小人先抽一个**文化**，姓和名都从同一个文化池里取，再用**当前游戏语言**的文字写出来。不会出现「日文名 + 英文姓」这种混搭。

## 功能

- 一个小人 = 一个文化，姓与名同源。
- 文字跟着游戏语言变：
  - 中文界面 → 全部汉字（外国名按读音音译）
  - 日文界面 → 中/日文化写汉字，其他文化写片假名
  - 英文/其他拉丁界面 → 罗马字
  - 韩文界面 → 韩国文化写谚文（其他文化暂用罗马字）
- 32 个文化池：中文、日文、韩文、英文、法文、德文、西班牙文、意大利文、俄文、北欧、阿拉伯、印度、荷兰、波兰、土耳其、越南、巴西葡语、斯瓦希里、波斯、希腊、葡萄牙、芬兰、匈牙利、捷克、罗马尼亚、乌克兰、希伯来、泰国、印尼、菲律宾、约鲁巴、蒙古。
- 捏人界面的骰子按钮走同一条生成路径，设置立即生效。
- 可以固定一个文化（例如永远出日文名），也可以「全球混合」。

## 名字池是数据

`NameCultures/*.txt`，每行 `key=value`，值写成 `原生写法|罗马字`：

```
id=japanese
name=Japanese
script=Japanese
order=given-first
last=佐藤|Sato
firstmale=蓮|Ren
firstfemale=結衣|Yui
```

改名字池不需要重新编译。

## 编译

```
dotnet build Source/MicvChanChineseNames.csproj -c Release
```

依赖游戏根目录的 `Assembly-CSharp.dll`、`UnityStubs.dll`，以及 Harmony。

## 自测（不用开游戏）

```
dotnet run --project Test/TranslitTest.csproj -- <模组根目录>
```

检查所有文化是否载入，以及输出文字是否和所选语言一致。

## 许可

MIT。
