namespace SmartUBK.Interfaces
{
    /// <summary>
    /// Window configuration service for platform-specific window settings
    /// </summary>
    public interface IWindowConfigService
    {
   /// <summary>
        /// Default window width
     /// </summary>
        int DefaultWidth { get; }

 /// <summary>
        /// Default window height
        /// </summary>
        int DefaultHeight { get; }

      /// <summary>
        /// Minimum window width
        /// </summary>
    int MinimumWidth { get; }

      /// <summary>
  /// Minimum window height
        /// </summary>
        int MinimumHeight { get; }

        /// <summary>
        /// Maximum window width (null for no limit)
      /// </summary>
        int? MaximumWidth { get; }

   /// <summary>
        /// Maximum window height (null for no limit)
 /// </summary>
        int? MaximumHeight { get; }
    }
}
