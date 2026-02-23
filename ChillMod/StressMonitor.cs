using System;
using HarmonyLib;
using Klei.AI;
using PeterHan.PLib.Core;
using UnityEngine;

namespace Lavriko.ChillMod
{
    public class StressMonitor : KMonoBehaviour, ISim1000ms, IRefreshUserMenu
    {
        private AmountInstance stressAmount;
        private Health health;
        private Effects effects;

        private static readonly Action<Health> HealthKillDelegate =
            AccessTools.MethodDelegate<Action<Health>>(AccessTools.DeclaredMethod(typeof(Health), "Kill"));

        protected override void OnPrefabInit()
        {
            base.OnPrefabInit();
            Subscribe((int)GameHashes.RefreshUserMenu, OnRefreshUserMenu);
        }

        protected override void OnSpawn()
        {
            base.OnSpawn();
            stressAmount = Db.Get().Amounts.Stress.Lookup(gameObject);
            health = GetComponent<Health>();
            effects = GetComponent<Effects>();
        }

        protected override void OnCleanUp()
        {
            Unsubscribe((int)GameHashes.RefreshUserMenu, OnRefreshUserMenu);
            base.OnCleanUp();
        }

        public void OnRefreshUserMenu(object data)
        {
            OnRefreshUserMenu();
        }

        public void OnRefreshUserMenu()
        {
            // Adding a debug button to increase stress by 10%
            Game.Instance?.userMenu?.AddButton(gameObject, new KIconButtonMenu.ButtonInfo(
                "action_building_cancel",
                "Debug: +10% Stress",
                OnDebugIncreaseStress,
                tooltipText: "Increases stress by 10% for testing."));
        }

        private void OnDebugIncreaseStress()
        {
            if (stressAmount != null)
            {
                stressAmount.value = Math.Min(100f, stressAmount.value + 10f);
            }
        }

        public void Sim1000ms(float dt)
        {
            if (stressAmount != null && health != null)
            {
                // Stress is 0-100.
                if (stressAmount.value >= ChillModOptions.StressThreshold)
                {
                    // don't kill twice
                    if (health.hitPoints > 0)
                    {
                        KillDupe();
                        Destroy(this); // no point to store monitor on a dup, when he's killed
                    }
                }

                if (effects != null)
                {
                    var effectId = ChillModEffects.HighStressOxygenPenaltyId;
                    if (stressAmount.value >= ChillModOptions.OxygenPenaltyThreshold)
                    {
                        if (!effects.HasEffect(effectId))
                        {
                            effects.Add(effectId, true);
                        }
                    }
                    else
                    {
                        if (effects.HasEffect(effectId))
                        {
                            effects.Remove(effectId);
                        }
                    }
                }
            }
        }

        private void KillDupe()
        {
            Debug.Log($"ChillMod: Dupe {gameObject.name} reached {stressAmount.value}% stress. Terminating.");
            try
            {
                var dupeName = gameObject.GetProperName();
                var stressLevel = stressAmount.value;
                
                HealthKillDelegate(health);
                
                MessageBox.Show($"{dupeName} has been terminated due to high stress ({stressLevel:F0}%).", "Duplicant Terminated");
            }
            catch (Exception e)
            {
                Debug.LogError($"ChillMod: Failed to kill dupe {gameObject.name}: {e.Message}");
            }
        }
    }
}
