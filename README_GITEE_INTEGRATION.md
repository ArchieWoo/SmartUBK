# SmartUBK - Gitee 数据初始化功能

## 功能说明

程序已集成从 Gitee 仓库自动拉取数据的功能。首次运行时，如果没有本地数据，会自动显示初始化页面。

## Gitee 仓库配置

- **仓库地址**: https://gitee.com/wuqi365/smart-ubkdatabase
- **数据文件**: export.csv
- **分支**: master

## 使用流程

### 首次启动

1. 启动应用程序
2. 如果本地没有数据（`ubkdata.json` 不存在），会自动显示初始化页面
3. 在初始化页面：
   - 可以选择输入 Gitee Personal Access Token（如果仓库是公开的可以留空）
   - 点击"开始初始化"按钮
   - 程序会从仓库下载 `export.csv` 文件
   - 解析 CSV 并保存为本地 JSON 文件（`ubkdata.json`）
   - 显示成功消息，例如："数据初始化成功！共加载 100 条记录。"
   - 自动跳转到主页面

### 设置页面 - 管理仓库配置

应用现在包含一个**设置页面**（Settings Tab），您可以在这里：

#### 查看和修改配置

1. **查看仓库信息**
   - Owner: wuqi365
   - Repository: smart-ubkdatabase
   - Branch: master
   - CSV File: export.csv

2. **管理 Access Token**
   - 在 "Access Token" 部分输入或修改您的 Gitee Token
   - 点击 "Save Token" 保存
   - Token 会加密保存在本地，下次自动使用

3. **数据管理操作**
   - **Re-initialize from Gitee**: 重新从仓库下载数据（会覆盖本地数据）
   - **Clear Local Data**: 清除所有本地数据

4. **查看数据状态**
   - 页面顶部显示当前本地数据的记录数

### 获取 Gitee Token（可选）

如果仓库是私有的，需要提供访问令牌：

1. 登录 Gitee
2. 进入设置 > 私人令牌
3. 创建新令牌，选择 `projects` 权限
4. 复制令牌
5. 在应用的设置页面粘贴并保存

## Token 和配置存储位置

### Token 存储
```
位置: FileSystem.AppDataDirectory/config.json
格式: {"GiteeToken": "your_token_here"}
```

### 数据存储
```
位置: FileSystem.AppDataDirectory/ubkdata.json
格式: JSON 数组，包含所有 UBK 记录
```

### 修改配置的方式

1. **通过设置页面**（推荐）
   - 打开应用
   - 点击底部 "Settings" 标签
   - 在设置页面修改 Token
   - 点击 "Save Token" 保存

2. **直接编辑配置文件**
   - 找到 `FileSystem.AppDataDirectory/config.json`
   - 编辑 JSON 文件
   - 重启应用

## 技术实现

### 新增的服务

1. **IConfigService / ConfigService**
   - 管理配置信息（仓库地址、Token等）
   - Token 保存在本地配置文件中，下次使用时自动填充

2. **IInitializationService / InitializationService**
   - 检查本地数据是否存在
   - 从 Gitee 拉取 CSV 文件
   - 解析并保存为 JSON

3. **IGitService / GiteeService**
   - 通过 Gitee API 拉取文件
   - 支持 Token 认证

### 新增的页面

1. **StartupPage**
   - 首次启动时显示的初始化页面
   - 仅在没有本地数据时显示

2. **SettingsPage**
   - 设置和配置管理页面
   - 通过底部 Tab 随时访问
   - 包含所有配置和数据管理功能

### 启动流程

```
App启动 
  → 检查本地数据
    → 如果有数据 → 显示 MainPage (TabBar)
    → 如果无数据 → 导航到 StartupPage
      → 用户初始化数据
        → 成功后跳转到 MainPage
```

### 应用界面结构

```
TabBar
├── Home (MainPage)
│   └── 显示和搜索 UBK 数据
└── Settings (SettingsPage)
    ├── 数据状态显示
    ├── 仓库配置查看
    ├── Token 管理
    └── 数据管理操作
```

## 文件结构

```
SmartUBK/
├── Services/
│   ├── IConfigService.cs           # 配置服务接口
│   ├── ConfigService.cs            # 配置服务实现
│   ├── IInitializationService.cs  # 初始化服务接口
│   ├── InitializationService.cs   # 初始化服务实现
│   ├── IGitService.cs              # Git服务接口
│   ├── GiteeService.cs             # Gitee服务实现
│   ├── DataService.cs              # 数据服务（已更新）
│   └── ...
├── ViewModels/
│   ├── StartupViewModel.cs         # 启动页ViewModel
│   ├── SettingsViewModel.cs        # 设置页ViewModel
│   └── ...
├── Pages/
│   ├── StartupPage.xaml            # 启动页面
│   ├── StartupPage.xaml.cs
│   ├── SettingsPage.xaml           # 设置页面
│   ├── SettingsPage.xaml.cs
│   └── ...
├── Converters/
│   ├── InvertedBoolConverter.cs    # Bool反转转换器
│   └── StringNotEmptyConverter.cs  # 字符串非空转换器
└── ...
```

## 常见问题

### Q: 如何更新数据？
**A**: 进入 Settings 页面，点击 "Re-initialize from Gitee" 按钮。

### Q: Token 保存在哪里？
**A**: Token 保存在 `FileSystem.AppDataDirectory/config.json` 文件中。

### Q: 如何切换到不同的仓库？
**A**: 当前仓库信息硬编码在 `ConfigService` 中。如需更改，请修改该文件的属性值。

### Q: 数据同步是自动的吗？
**A**: 不是。需要手动在设置页面点击重新初始化按钮来更新数据。

## 错误处理

- 如果网络连接失败，会显示错误消息
- 如果 CSV 解析失败，会显示错误消息
- 用户可以在设置页面随时重试初始化操作

## 注意事项

1. **网络权限**: 确保应用有网络访问权限
2. **Token 安全**: Token 以明文存储在本地配置文件中，注意安全性
3. **数据更新**: 通过设置页面的重新初始化功能更新数据
4. **配置修改**: 使用设置页面管理所有配置，无需手动编辑文件
