using System;
using DevExpress.LookAndFeel;

namespace CampusOne.UI
{
    internal static class AppTheme
    {
        public static void Apply()
        {
            // Bezier là skin phẳng, nền sáng, ít màu — hợp với giao diện tối giản.
            if (!SetSkin("Bezier"))
                SetSkin("WXI");
        }

        public static bool SetSkin(string skinName)
        {
            try
            {
                UserLookAndFeel.Default.SetSkinStyle(skinName);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
