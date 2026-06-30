using Lively.Models.Enums;

namespace Lively.Helpers
{
    public static class ThemeHelper
    {
        /// <summary>
        /// Resolves <see cref="AppTheme.Auto"/> to the actual system theme;
        /// returns other values unchanged.
        /// </summary>
        public static AppTheme ResolveTheme(AppTheme theme)
        {
            return theme == AppTheme.Auto ? ThemeUtil.GetWindowsTheme() : theme;
        }
    }
}
