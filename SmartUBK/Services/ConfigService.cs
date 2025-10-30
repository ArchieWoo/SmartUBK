using SmartUBK.Interfaces;

namespace SmartUBK.Services
{
    public class ConfigService : IConfigService
    {
        // 硬编码的仓库配置信息 - 不对外开放
        private const string GITEE_OWNER = "wuqi365";
        private const string GITEE_REPO = "smart-ubkdatabase";
        private const string GITEE_BRANCH = "master";
        private const string CSV_FILENAME = "export.csv";
        
        // 在这里设置您的 Gitee Personal Access Token
        // 获取方式: Gitee > 设置 > 私人令牌 > 创建新令牌 (需要 projects 权限)
        private const string GITEE_TOKEN = "a42f8fc301a12429e7810f92f1a0de1e"; // TODO: 在这里填入您的 Token

        public ConfigService()
        {
        }

        public string GiteeOwner => GITEE_OWNER;
        public string GiteeRepo => GITEE_REPO;
        public string GiteeBranch => GITEE_BRANCH;
        public string CsvFileName => CSV_FILENAME;

        public string? GiteeToken
        {
            get => string.IsNullOrEmpty(GITEE_TOKEN) ? null : GITEE_TOKEN;
            set { } // 不允许外部修改
        }
    }
}
