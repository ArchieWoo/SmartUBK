using SmartUBK.Interfaces;

namespace SmartUBK.Services
{
    /// <summary>
    /// Default window configuration for the application
    /// </summary>
    public class WindowConfigService : IWindowConfigService
    {
        public int DefaultWidth => 1400;
        public int DefaultHeight => 900;
    public int MinimumWidth => 1200;
      public int MinimumHeight => 700;
        public int? MaximumWidth => null;  // No maximum limit
        public int? MaximumHeight => null; // No maximum limit
    }
}
