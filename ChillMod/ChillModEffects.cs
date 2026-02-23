using HarmonyLib;
using Klei.AI;
using STRINGS;

namespace Lavriko.ChillMod
{
    [HarmonyPatch(typeof(Db), "Initialize")]
    public static class Db_Initialize_Patch
    {
        public static void Postfix()
        {
            ChillModEffects.RegisterEffects();
        }
    }

    public static class ChillModEffects
    {
        public const string HighStressOxygenPenaltyId = "HighStressOxygenPenalty";

        public static void RegisterEffects()
        {
            var db = Db.Get();
            
            // Create the effect: ID, Name, Tooltip, Duration (0 for infinite/manual control), ShowInUI, TriggerFloatingText, IsBad, Icon, etc.
            var effect = new Effect(
                HighStressOxygenPenaltyId,
                "High Stress",
                "This duplicant is extremely stressed and is breathing much faster than usual.",
                0f, 
                true, 
                true, 
                true
            );

            // Add the modifier: AttributeID, Value, Description, IsMultiplier, UIOnly, ReadOnly
            // 2.0f multiplier means +200%, total 300% (triple)
            effect.Add(new AttributeModifier(
                db.Attributes.AirConsumptionRate.Id,
                2.0f,
                "High Stress",
                true
            ));

            db.effects.Add(effect);
        }
    }
}
