# Smithbox 本地化（多语言资源）说明

适用版本：3.0.1+（本轮改造）。实现分为三层：

| 位置 | 职责 |
|---|---|
| `src/Smithbox.Program/Interface/Localization.cs`（`LOC`） | 界面 UI 文本加载；`LOC.CurrentLanguageFolder` 给出当前界面语言目录名（`Languages.json` 的 `Folder`，如 `Chinese`） |
| `src/Smithbox.Program/Interface/LocalizedAssets.cs` | `LocalizedAssetResolver`（纯路径解析，可单测）+ `LocalizedAssets`（当前项目/语言上下文、缓存失效事件、项目数据重载） |
| `src/Smithbox.Program/Editors/Common/Data/LocalizedDataMerge.cs` | 按条目合并（别名、行名称、注解、枚举/分类语言节点、Graph/RowFMG、TAE、Asset Masks、Map Object Names） |

## 1. 统一解析器

`LocalizedAssetResolver(baseAssetsRoot, projectPath, languageFolder)` 对任意资源给出 4 层候选路径（优先级从高到低）：

1. **项目级当前语言**：`<项目>/.smithbox/Assets/.../<Lang>/...`
2. **基础当前语言**：`<程序目录>/Assets/.../<Lang>/...`（安装目录语言包）
3. **项目级默认/旧式**：`<项目>/.smithbox/Assets/...`（项目自带默认数据 / 旧式平铺文件）
4. **基础英文/默认**：`<程序目录>/Assets/...`（随程序发布的英文文件）

两种路径布局：

- **子目录语言布局**（`GetSubfolderLanguageCandidates`）：默认是平铺文件，本地化文件放在同级 `<Lang>` 子目录。
  例：`ESD/Docs/ER.json` → `ESD/Docs/<Lang>/ER.json`。
- **语言目录布局**（`GetLanguageFolderCandidates`）：默认（英文）也在语言目录里。
  例：`PARAM/ER/Param Annotations/X.json` → `PARAM/ER/Param Annotations/<Lang>/X.json`。

`LocalizedAssetResolver` 不读全局状态，所有路径都基于传入的根目录，单元测试直接使用临时目录验证。
`LocalizedAssets` 提供运行时入口：`CurrentLanguageFolder`（来自 `LOC`）、`CurrentProjectPath`（当前选中项目）、`Create()/CreateForProjectPath()`、`Invalidate()`（触发 `Changed` 事件清缓存）、`OnProjectChanged()`、`OnLanguageChanged()`、`OnAnnotationLanguageChanged()`、`RefreshProjectDataAsync()`。

合并语义：

- **按条目合并**：高优先级条目覆盖同 key 的低优先级条目，缺失条目继续向更低层回退。用于别名（按 `ID`）、行名称（param + 行 ID）、PARAM/GPARAM/TAE 注解（param/字段、事件/字段、组/字段 ID）、枚举/分类（Key + 语言节点）、Graph/RowFMG（Param/RowID、Param）、Asset Masks（model + section/mask）、Map Object Names（map Name + 条目 ID）。
- **整文件回退**：第一个存在的文件生效。用于 Script Docs（`<game>.json`）、LUA AI Methods。
- **界面 UI**：仅基础语言包（英文兜底 + 基础当前语言按 key 覆盖），**不做项目级覆盖**。

## 2. 资源布局与优先级

### 2.1 原有 9 类原生多语言（保持 3.0.1 语言包原样可用）

- 界面 UI（仅基础包，无项目级覆盖）：`Assets/Localization/Languages.json`、`Assets/Localization/<Lang>/*.json`、`Assets/Localization/English/System-Languages.json`；英文兜底，当前语言按 key 覆盖。
- PARAM：`PARAM/Annotation Languages.json`、`PARAM/<Game>/Row Import Languages.json`、`PARAM/<Game>/Param Annotations/<Lang>/*.json`、`PARAM/<Game>/Param Row Names/<Lang>/*.json`、`PARAM/<Game>/Param Enums/*.json`、`PARAM/<Game>/Param Categories/*.json`
- GPARAM：`GPARAM/Annotation Languages.json`、`GPARAM/<Game>/Gparam Annotations/<Lang>/*.json`、`GPARAM/<Game>/Gparam Enums/*.json`
- TAE：`TAE/<Game>/Annotations/<Lang>/*.json`、`TAE/<Game>/Enums/*.json`

新增项目级覆盖路径（界面 UI 不在此列；其余资源镜像到 `<项目>/.smithbox/Assets/` 下相同相对路径）：

- PARAM 注解 / 行名称：`.smithbox/Assets/PARAM/<Game>/Param Annotations/<Lang>/*.json`、`.../Param Row Names/<Lang>/*.json`，按 param / 字段 / 行 ID 合并。
- 枚举 / 分类（语言节点文件）：`.smithbox/Assets/PARAM/<Game>/Param Enums/*.json`、`.../Param Categories/*.json`、`.../GPARAM/<Game>/Gparam Enums/*.json`、`.smithbox/Assets/TAE/<Game>/Enums/*.json`。按 `Key` 合并条目，条目内按 `Language` 节点合并；节点缺失时回退英文节点（`GetName()/GetDescription()/GetDisplayName()` 已实现当前语言 → English → 空）。
- GPARAM / TAE 注解：`.smithbox/Assets/GPARAM/<Game>/Gparam Annotations/<Lang>/*.json`、`.smithbox/Assets/TAE/<Game>/Annotations/<Lang>/*.json`，按组/字段、事件/字段合并。
- 注解语言列表：基础 `Annotation Languages.json` 为准，项目 `.smithbox/Assets/(PARAM|GPARAM)/Annotation Languages.json` 可追加/覆盖语言注册。

### 2.2 新增多语言支持的单语言资源

基础侧（`Assets/` 下）：原英文/默认文件保留，本地化文件放同级 `<Lang>` 子目录。

| 资源 | 基础当前语言/默认路径 | 项目级当前语言/旧式路径 | 合并方式 |
|---|---|---|---|
| 源别名 | `Aliases/<Game>/<Lang>/<Type>.json`；默认 `Aliases/<Game>/<Type>.json` | `Aliases/<Game>/<Lang>/<Type>.json`；旧式 `Aliases/<Type>.json`（无游戏目录） | 按 `ID` 合并 |
| 脚本悬停文档 | `ESD/Docs/<Lang>/<Game>.json`、`HAVOK/Script Docs/<Lang>/<Game>.json`、`LUA/Docs/<Lang>/<Game>.json` | `.smithbox/Assets/` 下同路径（旧式平铺 `ESD/Docs/<Game>.json` 等） | 整文件回退 |
| LUA AI Methods | `LUA/<Lang>/AI Methods.json`（默认 `LUA/AI Methods.json`） | `.smithbox/Assets/LUA/<Lang>/AI Methods.json`（旧式平铺同 LUA 下） | 整文件回退 |
| Graph Annotations | `PARAM/<Game>/Graph Annotations/<Lang>/Annotations.json`（默认平铺 `Annotations.json`） | `.smithbox/Assets/PARAM/<Game>/Graph Annotations/<Lang>/Annotations.json`（旧式平铺） | 按 `(Param, RowID)` 合并 |
| Row FMG Annotations | `PARAM/<Game>/Row FMG Annotations/<Lang>/Annotations.json`（默认平铺） | 同上镜像路径（旧式平铺） | 按 `Param` 合并 |
| MSB Map Object Names | `MSB/<Game>/Map Object Names/<Lang>/<map>.json`（默认平铺） | `.smithbox/Project/Map Object Names/<Lang>/<map>.json`；旧式平铺 `.smithbox/Project/Map Object Names/<map>.json` | 按 map `Name` + 条目 `ID` 合并 |
| MSB Asset Masks（审计补充） | `MSB/<Game>/Asset Masks/<Lang>/<model>.json`（默认平铺） | `.smithbox/Assets/MSB/<Game>/Asset Masks/<Lang>/<model>.json`（旧式平铺） | 按 `model` + section `mask` 合并 |

#### 别名优先级（明确约定）

1. `.smithbox/Assets/Aliases/<Game>/<Lang>/<Type>.json`（项目级多语言）
2. `Assets/Aliases/<Game>/<Lang>/<Type>.json`（基础语言包）
3. `.smithbox/Assets/Aliases/<Type>.json`（旧式平铺项目别名，兼容现有项目）
4. `Assets/Aliases/<Game>/<Type>.json`（基础英文）

同类型内按 `ID` 合并，高优先级覆盖同 ID，其余条目继续回退。`Project_Alias_Editor_Use_Base_Source` 控制第 2、4 层，`Project_Alias_Editor_Use_Project_Source` 控制第 1、3 层。`AliasHelper` 的动画索引缓存在别名重载/项目切换/语言切换时清空。`AnimationRetargetSource` 读取其他项目别名时复用同一套加载逻辑。

> 注意：`ProjectAliasMenu` 的保存仍写入项目旧式平铺文件 `.smithbox/Assets/Aliases/<Type>.json`（不写基础语言包）。由于优先级 2 高于 3，当基础语言包对同一别名 ID 提供了译文时，基础语言包的条目会盖过旧式平铺文件；需要在项目中覆盖基础语言包译文时，请把项目文件放在 `.smithbox/Assets/Aliases/<Game>/<Lang>/<Type>.json`。这是按既定优先级产生的已知限制。

#### Map Object Names 解析规则

按 map 文件/条目逐层合并，不再“项目目录存在就完全屏蔽基础目录”：

`项目当前语言 > 基础当前语言 > 项目平铺 > 基础英文`

某一层缺少某个 map 文件时，该 map 继续从更低层加载；同一 map 缺少的条目继续从更低层补齐。

#### Graph / Row FMG 开关语义

- `Param_Editor_Enable_Graph_Annotation_Addition` / `..._Row_FMG_Annotation_Addition`：是否叠加项目层（项目当前语言、项目平铺）。
- `Param_Editor_Enable_Graph_Annotation_Override` / `..._Row_FMG_Annotation_Override`：为 true 时只使用项目层（不读基础层）；为 false 时项目层覆盖在基础层之上合并。

### 2.3 语言选择

- **默认跟随界面语言**（`Startup.Current.Program_Language` → `LOC.CurrentLanguageFolder`）：界面 UI（仅基础语言包）、源别名、脚本悬停文档、LUA AI Methods、Graph/RowFMG Annotations、MSB Map Object Names、MSB Asset Masks。
- **保留原有独立设置（均有首选项界面入口）**：
  - 系统 → 常规 → 程序语言（`SystemPrefs.System_Program_Language`）：下拉项来自 `Localization/Languages.json`。
  - 参数编辑器 → 常规 → 注释语言（`ParamEditorPrefs.ParamEditor_Annotation_Language`）：控制 PARAM 注解/行名称/枚举/分类与 TAE 注解；下拉项来自基础及项目 `.smithbox/Assets/PARAM/Annotation Languages.json`。
  - 图形参数编辑器 → 常规 → 注释语言（`GparamEditorPrefs.GparamEditor_Annotation_Language`）：控制 GPARAM 注解/枚举；下拉项来自基础及项目 `.smithbox/Assets/GPARAM/Annotation Languages.json`，显示名优先取注册项的 `Key`，没有 `Key` 时显示 `Name`。
  - 在首选项里切换「程序语言」时，若 PARAM/GPARAM 的注册语言里存在同名语言，会自动同步这两个注释语言设置（用户仍可在各自编辑器页签单独覆盖）；这样选一次「简体中文」即可同时切换界面与注解，无需手改 `Configuration.json`。
- 基础包 `PARAM/Annotation Languages.json` 与 `GPARAM/Annotation Languages.json` 已注册 `Chinese`（文件夹 `Chinese`），`PARAM/ER/Row Import Languages.json` 也补上了与 `PARAM/ER/Param Row Names/Chinese` 对应的 `Chinese` 选项；项目 `.smithbox` 可继续追加或覆盖注册。这些设置仍按“项目优先 → 基础语言回退 → 英文回退”解析，参数语言切换时会重新加载 TAE 注解。`ParamEditorPrefs` 的注释语言/行导入语言下拉对旧配置中已失效的语言值做兜底，不会因找不到注册项而崩溃。

### 2.4 生命周期与缓存失效

- 项目打开/重载/切换：`ProjectOrchestrator` 在选中项目后调用 `LocalizedAssets.OnProjectChanged()` → `Invalidate()`（清空 `ScriptDocs`、`LuaAiMethods`、`AliasHelper` 缓存；界面 UI 文本不受项目影响）。
- 项目关闭（无剩余选中项目）：同样调用 `OnProjectChanged()`，静态缓存回到仅基础语言包状态。
- 切换界面语言（`SystemPrefs`）：`LocalizedAssets.OnLanguageChanged()` → `LOC.Load()` + 清缓存 + 后台重载所有已初始化项目的本地化数据（别名、PARAM 注解/枚举/分类/Graph/RowFMG、GPARAM 注解/枚举、Map Object Names/Asset Masks、TAE 懒加载清理）。
- 切换注解语言（`ParamEditorPrefs` 或 `SystemPrefs` 自动同步）：调用 `LocalizedAssets.OnAnnotationLanguageChanged()`，清理 TAE 懒加载数据，下次使用按新语言读取。
- 普通项目数据加载本身使用各自 `Project.Descriptor.ProjectPath` + 当前语言，在项目初始化阶段即按上述优先级生效。

### 2.5 资源审计（`Assets/`）

需要/已支持多语言：上述所有用户可见文本资源。

不纳入多语言（技术标识符/元数据/无代码引用的遗留资源）：

- `Help/`（代码未引用的遗留文档）
- `EMEVD/Names/*.tsv`、`EMEVD/Layouts`、`EMEVD/Templates`（脚本标识符/布局）
- `HAVOK/Script Annotations/`（Env/Act 标识符）
- `ESD/Catalogues/`（脚本命令/函数目录，标识符与签名）
- `PARAM/<Game>/Param Meta`（XML 元数据/类型信息）、`Param Defs`、`Field Layouts`（带语言节点但属技术布局，按需另行处理）、`Param Commutativity Groups`、`Field Reference Groups`、`Param Reloader`、`Icon Configurations`、`Tdfs`、`Upgrader Diffs`
- `File Dictionaries/`、`EVENTFLAG/ER/Tile Table.json`、`MSB/<Game>/Meta`（XML 注释）、`MSB/<Game>/GrassAssets.json`、`SpeedTreeAssets.json`（ID 列表）
- `FMG/`（游戏文本模板）、`CUTSCENE/MQB Meta.json`、`Character Reloader/`（偏移表）等加载器/技术数据
- `Aliases/` 的旧式平铺文件（英文默认数据，属于待翻译源；新增译文放 `<Lang>` 子目录）

### 2.6 新增一种可本地化资源

1. 选择布局：默认平铺 + `<Lang>` 子目录（`LocalizedAssetResolver.GetSubfolderLanguageCandidates`）或语言目录布局（`GetLanguageFolderCandidates`）；若路径规则特殊（如别名/Map Object Names 的旧式路径不同），直接构造 4 个相对路径并调用 `GetCandidates(projectCurrentRel, baseCurrentRel, projectDefaultRel, baseDefaultRel)`。
2. 在加载处用 `LocalizedAssets.CreateForProjectPath(projectPath, languageFolder)` 得到 resolver；整文件资源用 `ResolveFirstExisting`，按条目资源用 `LocalizedAssetResolver.MergeOrder(candidates)` 从低到高读取并调用/新增 `LocalizedDataMerge` 合并方法。
3. 在 `LocalizedAssets.RefreshProjectDataAsync` 中加入该数据的重载调用（若为静态缓存，订阅 `LocalizedAssets.Changed` 清缓存）。
4. 在 `Documentation/Localization.md` 的布局表登记基础/项目路径；如新增界面文案，走 `LOC.Get(key)` 并在 `Smithbox.Data/Assets/Localization/English/*.json` 补英文（中文同步到 `翻译项目/Assets/Localization/Chinese/*.json`）。
5. 在 `翻译项目/tools/smithbox_l10n/model.py` 的 `RESOURCE_POLICY` 登记路径（基础包 `OFFICIAL_MULTILANG` 的 `<Lang>` 路径、项目包 `PROJECT_ONLY` 的 `.smithbox/...` 路径），必要时更新 `package.py` 的映射。

## 3. 与翻译项目工具的配合

已同步更新 `D:\v\法环\翻译项目\tools\smithbox_l10n`：

- `model.py`：`RESOURCE_POLICY.OFFICIAL_MULTILANG` 增加基础 `<Lang>` 路径（`Aliases/ER/{folder}`、`ESD/Docs/{folder}`、`HAVOK/Script Docs/{folder}`、`LUA/Docs/{folder}`、`LUA/{folder}/AI Methods.json`、`PARAM/ER/Graph Annotations/{folder}`、`PARAM/ER/Row FMG Annotations/{folder}`、`MSB/ER/Map Object Names/{folder}`、`MSB/ER/Asset Masks/{folder}`）；`PROJECT_ONLY` 改为 `.smithbox/...` 多语言镜像路径（含旧式 `.smithbox/Assets/Aliases` 兼容，不含界面 UI）；`BASE_REPLACEMENT_ONLY` 收窄为真正不进入语言包的技术/旧式路径。
- `package.py`：
  - `build_project()` 输出 `.smithbox/Assets/Aliases/ER/<Lang>/<Type>.json`（同时保留旧式平铺 `.smithbox/Assets/Aliases/<Type>.json`），以及工作区中存在的其他新增 `<Lang>` 本地化资源镜像（Map Object Names 输出到 `.smithbox/Project/Map Object Names/<Lang>/`）。
  - `deploy()` 把旧式平铺别名工作副本部署为基础语言包的 `Assets/Aliases/ER/<Lang>/`，并部署到项目的 `.smithbox/Assets/Aliases/ER/<Lang>/` 与旧式平铺路径；其他新增本地化资源按相对路径部署。
  - `_archive_violations()` 改为白名单优先，避免新的 `<Lang>` 路径被旧的宽泛排除项误判。
- `aliases.py`：译文同时写入旧式平铺 `Assets/Aliases/ER/<Type>.json` 和新式 `Assets/Aliases/ER/<Lang>/<Type>.json`；读取时优先 `<Lang>`，缺失回退旧式平铺。

### 翻译项目仍需产出/对齐的精确路径清单

基础语言包（放入 `翻译项目/Assets/` 下，现有 9 类不变）：

- `Aliases/ER/<Lang>/<Type>.json`
- `ESD/Docs/<Lang>/ER.json`
- `HAVOK/Script Docs/<Lang>/ER.json`
- `LUA/Docs/<Lang>/ER.json`
- `LUA/<Lang>/AI Methods.json`
- `PARAM/ER/Graph Annotations/<Lang>/Annotations.json`
- `PARAM/ER/Row FMG Annotations/<Lang>/Annotations.json`
- `MSB/ER/Map Object Names/<Lang>/<map>.json`
- `MSB/ER/Asset Masks/<Lang>/<model>.json`

项目级（放入 `<项目>/.smithbox/` 下，按需；界面 UI 不做项目级）：

- `Assets/Aliases/ER/<Lang>/<Type>.json`（及旧式平铺 `Assets/Aliases/<Type>.json`）
- `Assets/ESD/Docs/<Lang>/ER.json`、`Assets/HAVOK/Script Docs/<Lang>/ER.json`、`Assets/LUA/Docs/<Lang>/ER.json`、`Assets/LUA/<Lang>/AI Methods.json`
- `Assets/PARAM/<Game>/Param Annotations/<Lang>/*.json`、`Assets/PARAM/<Game>/Param Row Names/<Lang>/*.json`、`Assets/PARAM/<Game>/Param Enums/*.json`、`Assets/PARAM/<Game>/Param Categories/*.json`、`Assets/PARAM/<Game>/Graph Annotations/<Lang>/Annotations.json`、`Assets/PARAM/<Game>/Row FMG Annotations/<Lang>/Annotations.json`
- `Assets/GPARAM/<Game>/Gparam Annotations/<Lang>/*.json`、`Assets/GPARAM/<Game>/Gparam Enums/*.json`
- `Assets/TAE/<Game>/Annotations/<Lang>/*.json`、`Assets/TAE/<Game>/Enums/*.json`
- `Project/Map Object Names/<Lang>/<map>.json`（旧式平铺 `Project/Map Object Names/<map>.json`）
- `Assets/MSB/<Game>/Asset Masks/<Lang>/<model>.json`

## 4. 已知限制

- 仅当前选中项目参与界面 UI 覆盖与静态缓存（Script Docs / LUA AI Methods）解析；其他打开的项目（含对比用的辅助项目）在重新选中后生效。语言切换时会重载所有已初始化项目的本地化数据对象。
- `ProjectAliasMenu` 保存写入旧式平铺项目别名文件，当基础语言包含同 ID 译文时会出现上述优先级遮盖；未改动旧版保存格式以保持工具/旧版本兼容。
- PARAM/GPARAM/TAE 注解的语言列表仍以基础注册文件为准，项目只能追加/覆盖注册；不存在的语言不会凭空创建。
- 新布局不改动游戏数据语义，只影响本地化资源查找/合并；其他游戏缺少 `<Lang>` 目录时自动回退英文默认。

## 5. 验证

### 自动化测试

- `dotnet build Smithbox.sln -c Release`：0 个错误。
- `dotnet test src/Smithbox.Tests/Smithbox.Tests.csproj -c Release`：全量 210 通过 / 9 跳过，其中本地化 15 个：
  - `LocalizationTests`（13）：4 层候选顺序与逐层回退、语言目录布局、无项目时仅基础层、别名按 ID 合并与开关、别名语言切换、Script Docs 整文件回退与缓存失效、LUA AI Methods 回退与失效、Param 枚举语言节点合并（当前语言→English）、Param 分类 DisplayNames 合并、Map Object Names 逐 map 回退与层优先级、Param Row Names 按 ID 合并回退。
  - `LocBaseLocalizationTests`（2）：`LOC.Load()` 仅读基础语言包（英文兜底 + 基础当前语言按 key 覆盖）、语言切换刷新文本且中文专有键不泄漏到 English；`<项目>/.smithbox/Assets/Localization/<Lang>` 存在时被忽略，项目切换不改变 UI 文本。测试在非并行 collection 中运行，通过 `LocalizedAssets.BaseAssetsRootOverride` 指向临时目录。
  - 测试辅助挂钩：`LocalizedAssets.BaseAssetsRootOverride`、`LocalizedAssets.ProjectPathOverride` 仅供测试/诊断使用，正常运行保持 `null`（分别回退到安装目录 `Assets` 与 `Orchestrator.SelectedProject`）。

### 无界面冒烟（真实语言包 + 真实项目数据）

用发布输出 `Smithbox.Release/Output/Assets`（已部署 3.0.1 中文包：`Localization/Chinese` 313 个文件）和真实项目 `Me3_Manager_1.5.2\配置一\整合002`（只读）执行临时测试脚本（原脚本已归档到 `.archive/RealPackSmokeTests.cs`，不参与常规构建；其中项目级 UI 覆盖步骤随本设计取消），仍成立的结果：

1. 语言 Chinese：`PREF_Program_Language` = `程序语言`；切 English = `Program Language`；切回 Chinese = `程序语言`。
2. 基础别名（旧式平铺 `Aliases/ER/MapNames.json` 为英文，705 条有名称条目）：`m10_00_00_00` = `Stormveil Castle`；加入真实项目旧式平铺 `.smithbox/Assets/Aliases/MapNames.json` 后 = `史东薇尔城`。
3. 临时项目新式 `.smithbox/Assets/Aliases/ER/Chinese/MapNames.json` 仅覆盖 `m10_00_00_00`：得到 `项目新式译名`，其余 704 条仍来自基础，总数不变。
4. Map Object Names：基础平铺英文（`m10_01_00_00` 62 条、`m11_10_00_00` 31 条）正常加载，首条 `church entrance`；项目 `.smithbox/Project/Map Object Names/Chinese/m10_01_00_00.json` 只覆盖 `教会入口` 一条为 `项目中文入口`，其余 61 条与 `m11` 仍来自基础；删除后恢复 `church entrance`。

### 界面冒烟（手动）

本环境不启动程序，以下留给人工确认：

1. 用发布输出启动（已带中文包）→ 界面为中文。
2. 首选项里把语言切到 English → 界面英文；切回 Chinese → 中文。
3. 打开/关闭项目只影响项目级数据（别名、注解、行名称等），界面文案始终来自基础语言包。
