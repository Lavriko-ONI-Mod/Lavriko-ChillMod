using UnityEngine;

namespace Lavriko.ChillMod
{
    public static class MessageBox
    {
        public static void Show(string message, string title = "ChillMod")
        {
            // Using ONI's built-in confirm dialog screen
            var screen = (ConfirmDialogScreen)KScreenManager.Instance.StartScreen(
                ScreenPrefabs.Instance.ConfirmDialogScreen.gameObject,
                Global.Instance.globalCanvas
            );
            screen.PopupConfirmDialog(
                message,
                null,
                null,
                null,
                null,
                title,
                "OK"
            );
        }
    }
}
