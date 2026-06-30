using Lively.Common;
using System;
using System.IO;

namespace Lively.Helpers
{
    public static class PlayerAvailabilityHelper
    {
        /// <summary>
        /// Checks if a player plugin file exists relative to the application base directory.
        /// </summary>
        public static bool IsPlayerAvailable(string partialPath)
        {
            return File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, partialPath));
        }

        /// <summary>
        /// Returns <paramref name="player"/> if it is available (per <paramref name="isAvailable"/>),
        /// otherwise returns <paramref name="defaultPlayer"/>.
        /// </summary>
        public static T GetAvailableOrDefault<T>(T player, bool isAvailable, T defaultPlayer)
        {
            return isAvailable ? player : defaultPlayer;
        }
    }
}
