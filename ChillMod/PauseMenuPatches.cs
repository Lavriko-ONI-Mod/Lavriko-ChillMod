using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using UnityEngine;

namespace Lavriko.ChillMod
{
    [HarmonyPatch(typeof(PauseScreen), "ConfigureButtonInfos")]
    public static class PauseMenuPatches
    {
        internal static readonly KButtonMenu.ButtonInfo ChillModButtonInfo = new KButtonMenu.ButtonInfo(
            "ChillMod Config",
            Action.NumActions,
            OnChillModButtonPressed
        );

        private static void OnChillModButtonPressed()
        {
            // Close pause menu first
            if (PauseScreen.Instance != null)
            {
                PauseScreen.Instance.Show(false);
            }
            ChillModMenu.Instance.Spawn();
        }

        internal static ColorStyleSetting chillModButtonStyle;
        internal static readonly Color DisabledColor = new Color32(0x6A, 0x69, 0x66, 0xFF);
        internal static readonly Color InactiveColor = new Color32(0x92, 0xC6, 0xD7, 0xFF); // A chill blue
        internal static readonly Color HoverColor = new Color32(0xA2, 0xD6, 0xE7, 0xFF);
        internal static readonly Color PressedColor = new Color32(0xB2, 0xE6, 0xF7, 0xFF);

        public static void Postfix(PauseScreen __instance, ref IList<KButtonMenu.ButtonInfo> ___buttons)
        {
            var buttons = ___buttons.ToList();
            // Insert after Resume and before Options usually
            buttons.Insert(Mathf.Min(buttons.Count, 5), ChillModButtonInfo);
            __instance.SetButtons(buttons);
        }
    }

    [HarmonyPatch(typeof(KButtonMenu), nameof(KButtonMenu.RefreshButtons))]
    public static class PauseScreen_RefreshButtons_Patch
    {
        public static void Postfix(KButtonMenu __instance)
        {
            if (__instance is PauseScreen)
            {
                if (PauseMenuPatches.ChillModButtonInfo.uibutton != null)
                {
                    if (PauseMenuPatches.chillModButtonStyle == null)
                    {
                        var style = ScriptableObject.CreateInstance<ColorStyleSetting>();
                        style.disabledColor = PauseMenuPatches.DisabledColor;
                        style.inactiveColor = PauseMenuPatches.InactiveColor;
                        style.hoverColor = PauseMenuPatches.HoverColor;
                        style.activeColor = PauseMenuPatches.PressedColor;
                        PauseMenuPatches.chillModButtonStyle = style;
                    }

                    var uibutton = PauseMenuPatches.ChillModButtonInfo.uibutton;
                    if (uibutton.bgImage.colorStyleSetting != PauseMenuPatches.chillModButtonStyle)
                    {
                        uibutton.bgImage.colorStyleSetting = PauseMenuPatches.chillModButtonStyle;
                        
                        // Set text color for better contrast
                        var texts = uibutton.GetComponentsInChildren<LocText>();
                        foreach (var locText in texts)
                        {
                            locText.color = new Color(0.1f, 0.2f, 0.3f); // Darker blue for text
                        }
                    }
                }
            }
        }
    }
}
