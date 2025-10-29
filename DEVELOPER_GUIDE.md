# SmartUBK - 配置指南

## ?? 配置 Gitee Token（开发者专用）

### Token 配置位置

Token 和仓库信息硬编码在程序中，不对外开放。需要在以下文件中配置：

**文件**: `SmartUBK/Services/ConfigService.cs`

```csharp
public class ConfigService : IConfigService
{
    // 硬编码的仓库配置信息 - 不对外开放
    private const string GITEE_OWNER = "wuqi365";
    private const string GITEE_REPO = "smart-ubkdatabase";
    private const string GITEE_BRANCH = "master";
    private const string CSV_FILENAME = "export.csv";
    
    // 在这里设置您的 Gitee Personal Access Token
    private const string GITEE_TOKEN = ""; // TODO: 在这里填入您的 Token
}
```

### 如何获取 Gitee Personal Access Token

1. 登录 [Gitee](https://gitee.com)
2. 点击右上角头像 → **设置**
3. 左侧菜单选择 **私人令牌**
4. 点击 **生成新令牌**
5. 设置令牌说明：`SmartUBK-DataSync`
6. 勾选权限：
   - ? `projects` - 访问仓库
   - ? `pull_requests` - 如果需要推送数据
7. 点击 **提交**
8. **复制生成的 Token**（只显示一次）
9. 粘贴到 `ConfigService.cs` 的 `GITEE_TOKEN` 常量中

### 配置示例

```csharp
private const string GITEE_TOKEN = "your_actual_token_here_1234567890abcdef";
```

?? **安全提示**：
- Token 包含在源代码中，请**不要**将此文件提交到公开仓库
- 建议在 `.gitignore` 中添加：
  ```
  **/ConfigService.cs
  ```
- 或者使用环境变量/配置文件（生产环境推荐）

---

## ?? 用户使用流程

### 首次启动

1. **启动应用**
   - 应用检测到没有本地数据
   - 自动显示初始化页面

2. **初始化数据**
   - 显示欢迎信息
   - 点击 **"Initialize Data"** 按钮
   - 应用自动从 Gitee 下载 `export.csv`
   - 解析并保存为本地 JSON

3. **完成**
   - 显示成功消息（例如："数据初始化成功！共加载 100 条记录。"）
   - 自动跳转到主页面

### 后续启动

- 直接加载本地数据
- 无需重新初始化

### 界面结构

```
SmartUBK App
└── ?? Home (主页)
    ├── 搜索 UBK 缩写
    ├── 搜索英文名称
    ├── 搜索德文名称
    ├── 浏览全部数据
    └── 添加新条目
```

---

## ?? 数据更新方式

由于 Token 硬编码在程序中，普通用户无法看到设置页面。

### 方式 1：重新安装应用（推荐给普通用户）

1. 卸载应用（清除数据）
2. 重新安装
3. 首次启动会自动下载最新数据

### 方式 2：手动删除数据文件（开发/测试）

**数据文件位置**：
```
位置: [AppDataDirectory]/ubkdata.json
配置: [AppDataDirectory]/config.json
```

**Windows 位置示例**：
```
C:\Users\[YourName]\AppData\Local\Packages\[AppPackageName]\LocalState\
```

**macOS/iOS 位置示例**：
```
~/Library/Application Support/[AppIdentifier]/
```

**Android 位置示例**：
```
/data/data/[com.yourcompany.smartubk]/files/
```

删除 `ubkdata.json` 后重新启动应用，会自动重新初始化。

---

## ??? 开发者功能

### 添加数据推送功能（未来实现）

如果需要将本地修改推送回 Gitee，可以：

1. 在 `IGitService` 添加推送方法
2. 在 `GiteeService` 实现推送逻辑
3. 使用硬编码的 Token 进行认证

示例代码结构：
```csharp
public interface IGitService
{
    Task<bool> PushJsonToGiteeAsync(string owner, string repo, string branch, 
        string filePath, string content, string commitMessage, string token);
}
```

### 数据同步策略建议

- **方案 A**: 应用启动时检查远程更新（需要版本号对比）
- **方案 B**: 定期后台同步（需要后台任务权限）
- **方案 C**: 手动触发更新（添加隐藏的开发者菜单）

---

## ?? 文件结构

```
SmartUBK/
├── Services/
│   ├── ConfigService.cs          # ? Token 配置位置
│   ├── GiteeService.cs           # Gitee API 交互
│   ├── InitializationService.cs # 初始化逻辑
│   ├── DataService.cs            # 数据管理
│   └── ...
├── ViewModels/
│   ├── StartupViewModel.cs       # 启动页逻辑
│   ├── MainViewModel.cs          # 主页逻辑
│   └── ...
├── Pages/
│   ├── StartupPage.xaml          # 初始化页面
│   ├── MainPage.xaml             # 主页面
│   └── ...
└── Models/
    └── UBKItemModel.cs           # 数据模型
```

---

## ? 常见问题

### Q: 如何更改仓库地址？
**A**: 修改 `ConfigService.cs` 中的常量：
```csharp
private const string GITEE_OWNER = "your_owner";
private const string GITEE_REPO = "your_repo";
```

### Q: Token 过期了怎么办？
**A**: 在 Gitee 重新生成 Token，更新 `ConfigService.cs` 中的 `GITEE_TOKEN`，重新编译应用。

### Q: 如何切换到其他分支？
**A**: 修改 `ConfigService.cs`：
```csharp
private const string GITEE_BRANCH = "develop"; // 或其他分支名
```

### Q: 可以使用 GitHub 吗？
**A**: 可以。需要修改 `GiteeService.cs` 的 URL 格式：
```csharp
// GitHub Raw URL: https://raw.githubusercontent.com/{owner}/{repo}/{branch}/{path}
var url = $"https://raw.githubusercontent.com/{owner}/{repo}/{branch}/{path}";
```

### Q: 数据存储在哪里？
**A**: 
- **数据文件**: `FileSystem.AppDataDirectory/ubkdata.json`
- **格式**: JSON 数组
- **大小**: 取决于 CSV 记录数

---

## ?? 安全最佳实践

1. **不要提交 Token 到版本控制**
   ```bash
   git add .gitignore
   echo "SmartUBK/Services/ConfigService.cs" >> .gitignore
   ```

2. **使用环境变量（生产环境）**
   ```csharp
   private static readonly string GITEE_TOKEN = 
       Environment.GetEnvironmentVariable("SMARTUBK_GITEE_TOKEN") ?? "";
   ```

3. **Token 权限最小化**
   - 只勾选必要的权限（`projects` 读取）
   - 定期更新 Token

4. **考虑使用配置文件**
   - 将敏感信息放在不提交的配置文件中
   - 使用加密存储

---

## ?? 版本历史

- **v1.0**: 初始版本，支持从 Gitee 拉取数据
- **v1.1**: 硬编码 Token，移除设置页面
- **未来**: 计划添加数据推送功能

---

## ?? 联系方式

如有问题，请联系开发团队或查看项目文档。
