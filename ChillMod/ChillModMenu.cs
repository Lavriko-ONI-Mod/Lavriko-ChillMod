using PeterHan.PLib.UI;
using UnityEngine;

namespace Lavriko.ChillMod
{
    public class ChillModMenu
    {
        private static ChillModMenu _instance;
        public static ChillModMenu Instance => _instance ??= new ChillModMenu();

        private KScreen _currentDialog;

        public void Spawn()
        {
            var pDialog = new PDialog("ChillModConfig")
                {
                    Title = "ChillMod Configuration",
                    Size = new Vector2(400.0f, 150.0f),
                    SortKey = 150.0f,
                    DialogBackColor = PUITuning.Colors.OptionsBackground,
                    DialogClosed = _ => { },
                }
                .AddButton("close", "Close", "Apply changes and close", PUITuning.Colors.ButtonPinkStyle);

            var content = new PPanel()
            {
                Alignment = UnityEngine.TextAnchor.MiddleCenter,
                FlexSize = new Vector2(1, 1),
                Spacing = 10
            };

            var thresholdLabel = new PLabel("ThresholdLabel")
            {
                Text = $"Stress Threshold: {ChillModOptions.StressThreshold:F0}%",
                TextAlignment = UnityEngine.TextAnchor.MiddleCenter
            };
            content.AddChild(thresholdLabel);

            // Using a slider to adjust threshold
            content.AddChild(new PLabel("SliderLabel") { Text = "Adjust Threshold (0-100%):" });

            content.AddChild(new PSliderSingle("StressSlider")
            {
                MinValue = 0f,
                MaxValue = 100f,
                InitialValue = ChillModOptions.StressThreshold,
                OnValueChanged = (source, value) =>
                {
                    ChillModOptions.StressThreshold = value;
                    var label = thresholdLabel.BuiltObject.GetComponentInChildren<LocText>();
                    if (label != null)
                    {
                        label.text = $"Stress Threshold: {value:F0}%";
                    }
                },
                FlexSize = new Vector2(1, 0)
            });

            var oxygenLabel = new PLabel("OxygenLabel")
            {
                Text = $"Oxygen Penalty Threshold: {ChillModOptions.OxygenPenaltyThreshold:F0}%",
                TextAlignment = UnityEngine.TextAnchor.MiddleCenter
            };
            content.AddChild(oxygenLabel);

            content.AddChild(new PLabel("OxygenSliderLabel") { Text = "Adjust Oxygen Penalty Threshold (0-100%):" });

            content.AddChild(new PSliderSingle("OxygenSlider")
            {
                MinValue = 0f,
                MaxValue = 100f,
                InitialValue = ChillModOptions.OxygenPenaltyThreshold,
                OnValueChanged = (source, value) =>
                {
                    ChillModOptions.OxygenPenaltyThreshold = value;
                    var label = oxygenLabel.BuiltObject.GetComponentInChildren<LocText>();
                    if (label != null)
                    {
                        label.text = $"Oxygen Penalty Threshold: {value:F0}%";
                    }
                },
                FlexSize = new Vector2(1, 0)
            });

            pDialog.Body.AddChild(content);

            var obj = pDialog.Build();
            if (obj.TryGetComponent(out KScreen dialog))
            {
                _currentDialog = dialog;
                dialog.Activate();
            }
        }
    }
}
