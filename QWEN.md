# GuideBook 项目上下文

## 项目概述

**GuideBook** 是一个基于 **.NET 8.0 WPF** 的桌面应用程序，用于管理和编辑 ATS（自动测试系统）模板配置文件（`.gbxml` 格式）。该项目采用模块化架构，使用 **Caliburn.Micro** MVVM 框架和 **Autofac** 依赖注入容器。

### 技术栈
- **框架**: .NET 8.0 Windows (WPF)
- **MVVM 框架**: Caliburn.Micro 5.0.258
- **依赖注入**: Autofac 9.0.0
- **编码支持**: GB2312（用于 XML 文件处理）

### 项目结构

```
GuideBook/
├── GuideBook.sln                 # Visual Studio 解决方案
├── GuideBook/                    # 主应用程序项目（WinExe）
│   ├── App.xaml.cs               # 应用程序入口，配置启动器
│   ├── Bootstrapper.cs           # Autofac + Caliburn.Micro 启动器
│   └── AssemblyInfo.cs           # 程序集配置
├── GuideBook.MainWindow/         # 主窗口模块（View + ViewModel）
│   ├── MainWindowModule.cs       # Autofac 模块注册
│   ├── ViewModels/               # ViewModel 层
│   │   ├── Interfaces/           # ViewModel 接口
│   │   ├── MainWindowViewModel.cs
│   │   ├── RibbonControlViewModel.cs
│   │   ├── EditControlViewModel.cs
│   │   ├── XMLTreeViewModel.cs
│   │   └── TabControl/           # Tab 控件相关 ViewModel
│   └── Views/                    # View 层（XAML）
├── GuideBook.Processor/          # 业务逻辑处理层
│   ├── ProcessorModuls.cs        # Autofac 模块注册
│   ├── Parse/                    # 解析处理器
│   │   ├── ParseProcessor.cs     # XML 解析服务
│   │   ├── ATSKeeper.cs          # ATS 数据保持器
│   │   ├── ITemplateConverter.cs # 旧模板转换接口（新增）
│   │   └── TemplateConverter.cs  # 旧模板转换实现（新增）
│   └── Moduels/                  # 功能模块
│       └── ATSTreeManager.cs     # ATS 树形结构管理器
├── GuideBook.Helper/             # 工具类库
│   ├── GBXML/                    # GBXML 数据模型（新模板）
│   │   ├── ATSTemplate.cs        # ATS 模板完整数据模型
│   │   ├── XMLHelper.cs          # XML 序列化/反序列化工具
│   │   └── CDataXmlBase.cs       # CDATA 基类
│   ├── OLDGBXML/                 # 旧模板数据模型（新增）
│   │   └── LegacyModels.cs       # 旧模板 30+ 个节点类
│   ├── Configs/                  # 配置相关
│   └── DLL_Call/                 # DLL 调用封装
└── TEST/                         # 测试控制台项目
```

### 解决方案项目依赖

```
GuideBook (主程序)
    └── GuideBook.MainWindow
            ├── GuideBook.Processor
            │   └── GuideBook.Helper
            └── GuideBook.Helper
```

## 构建和运行

### 前置条件
- .NET 8.0 SDK
- Visual Studio 2022 (推荐) 或 VS Code

### 构建命令

```bash
# 还原 NuGet 包
dotnet restore GuideBook.sln

# 构建整个解决方案
dotnet build GuideBook.sln

# 发布 Release 版本
dotnet publish GuideBook/GuideBook.csproj -c Release
```

### 运行应用程序

```bash
# 从主项目目录运行
dotnet run --project GuideBook/GuideBook.csproj

# 或从解决方案根目录运行
dotnet run --project GuideBook
```

### 运行测试项目

```bash
# TEST 项目是一个独立的控制台应用
dotnet run --project TEST/TEST.csproj
```

## 开发约定

### 架构模式
- **MVVM**: 使用 Caliburn.Micro 框架
  - View 类名以 `View` 结尾（如 `MainWindowView`）
  - ViewModel 类名以 `ViewModel` 结尾（如 `MainWindowViewModel`）
  - 使用 `Conductor<T>` 管理激活/非激活生命周期

### 依赖注入
- 所有服务通过 Autofac 模块注册
- 主程序模块：`MainWindowModule`、`ProcessorModuls`
- 使用接口契约（`I` 前缀）进行类型注册
- 属性注入通过 `BuildUp` 方法实现

### 命名空间约定
- `GuideBook.MainWindow.ViewModels.Interfaces` - ViewModel 接口
- `GuideBook.Processor.Moduels.Interfaces` - 处理器接口
- `GuideBook.Helper.GBXML` - GBXML 数据模型

### XML 处理规范
- GBXML 文件使用 **GB2312** 编码读取
- 序列化输出使用 **UTF-8** 编码（无 XML 声明）
- 使用自定义 `XMLHelper` 工具类进行序列化/反序列化
- 旧模板转换使用 `LegacyModels.cs` 中的 30+ 个类进行解析

### 代码风格
- 启用可空引用类型 (`<Nullable>enable</Nullable>`)
- 启用隐式 using (`<ImplicitUsings>enable</ImplicitUsings>`)
- 异步方法使用 `Async` 后缀
- 接口使用 `I` 前缀

### 旧模板转换服务（新增）
- **接口**: `ITemplateConverter` (`GuideBook.Processor.Parse`)
- **实现**: `TemplateConverter` 
- **注册**: `ProcessorModuls.cs` 中注册为单例
- **UI 入口**: RibbonControlView → "载入旧模板"按钮
- **转换流程**: 
  1. 文件对话框选择旧模板文件
  2. GB2312 编码反序列化为 `LegacyGuideBook`
  3. 调用 `ConvertToNewFormat()` 转换为 `ATSTemplate`
  4. 通过 `ATSKeeper` 保存并刷新 UI

## 核心功能

### ATS 模板管理
- 解析和序列化 `.gbxml` 格式的 ATS 配置文件
- 支持树形结构管理（Group → TestItem → SubItem）
- 支持节点的复制、粘贴、删除操作

### 旧模板转换（新增）
- 支持载入旧版 `.gbxml` 模板文件（`<guidebook>` 根节点）
- 自动转换为新版 `ATSTemplate` 格式
- 使用 GB2312 编码读取旧模板
- 完整的节点映射转换（items → Group, macrotest → TestItem）

### 数据模型层次
```
ATSTemplate
├── Device
│   ├── Group[]
│   │   └── TestItem[]
│   │       └── SubItem[]
├── GlobalParameters
├── InitScript (CDATA)
├── ScriptName (CDATA)
└── RptMap (报表映射)
```

## 关键类说明

| 类名 | 职责 |
|------|------|
| `AutofacBootstrapper` | 应用启动器，配置 DI 容器 |
| `MainWindowViewModel` | 主窗口协调器，管理子 ViewModel |
| `ParseProcessor` | XML 文件解析服务 |
| `ATSKeeper` | ATS 数据单例保持器 |
| `ATSTreeManager` | 树形节点操作管理器 |
| `XMLHelper` | XML 序列化/反序列化工具 |
| `ATSTemplate` | ATS 配置文件完整数据模型 |
| `TemplateConverter` | 旧模板转换服务（新增） |
| `LegacyGuideBook` | 旧模板根节点数据模型（新增） |
| `LegacyItems` | 旧模板测试项组（可嵌套）（新增） |
| `LegacyMacroTest` | 旧模板宏测试节点（新增） |
| `LegacyCommCmd` | 旧模板通讯命令节点（新增） |

## 旧模板结构（新增）

### 旧模板根节点 `<guidebook>`

**属性**: `name`, `id`, `test-type-file`, `macro-file`, `device-id`, `dev-by`, `version` 等 20+ 个

**子节点**:
- `<dataset>` - 数据集（多个）
- `<job-guide>` - 作业指导
- `<expr-script-mngr>` - 表达式脚本管理
- `<scriptmngr>` - 脚本管理
- `<script-init>`, `<script-name>`, `<script-result>` - 脚本相关
- `<rpt-map>` - 报表映射
- `<device>` - 设备

### `<device>` 节点结构
```
<device>
├── <device-model>
│   └── <ldevice>
│       └── <dataset>
│           └── <data>
│               └── <value>
├── <TestParameters>
│   └── <parameter>
└── <items> (可嵌套)
    ├── <expr-script>
    ├── <commcmd>
    │   ├── <cmd>
    │   ├── <datas>
    │   └── <dsv-script>
    ├── <macrotest>
    │   └── <para>
    ├── <items> (嵌套)
    ├── <script-init>
    ├── <script-name>
    ├── <script-result>
    ├── <rpt-map>
    └── <reports>
```

### 新旧模板节点映射
| 旧模板节点 | 新模板节点 |
|-----------|-----------|
| `<guidebook>` | `<ATSTemplate>` |
| `<items>` | `Group` |
| `<macrotest>` | `TestItem` |
| (无) | `SubItem` |
