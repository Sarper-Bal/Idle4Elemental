using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

namespace BulletHellTemplate
{
    /// <summary>
    /// Manages the UI and logic for the meta-progression talent tree.
    /// </summary>
    public class UITalentTree : MonoBehaviour
    {
        public static UITalentTree Singleton;

        [Header("UI References")]
        [Tooltip("Text element to display the current amount of Soul Crystals.")]
        public TextMeshProUGUI soulCrystalCountText;

        [Tooltip("The parent transform where talent UI elements will be instantiated.")]
        public Transform talentContainer;

        [Header("Data")]
        [Tooltip("A list of all talents available in the tree.")]
        public List<TalentData> allTalents;

        private const string SoulCrystalCurrencyId = "SOUL_CRYSTAL";

        private void Awake()
        {
            if (Singleton == null)
            {
                Singleton = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void OnEnable()
        {
            UpdateCurrencyDisplay();
            // In a real implementation, you would also generate the UI for the talents here.
        }

        /// <summary>
        /// Updates the displayed amount of Soul Crystals from PlayerSave.
        /// </summary>
        public void UpdateCurrencyDisplay()
        {
            int currentCrystals = PlayerSave.GetCurrency(SoulCrystalCurrencyId);
            if (soulCrystalCountText != null)
            {
                soulCrystalCountText.text = currentCrystals.ToString();
            }
        }

        /// <summary>
        /// Attempts to purchase a talent.
        /// </summary>
        /// <param name="talentToPurchase">The TalentData of the talent to be purchased.</param>
        public void PurchaseTalent(TalentData talentToPurchase)
        {
            if (talentToPurchase == null)
            {
                Debug.LogError("Talent to purchase is null.");
                return;
            }

            // 1. Check if already unlocked
            if (IsTalentUnlocked(talentToPurchase.talentId))
            {
                Debug.LogWarning("Talent '" + talentToPurchase.talentName + "' is already unlocked.");
                return;
            }

            // 2. Check prerequisites
            foreach (var prereq in talentToPurchase.prerequisites)
            {
                if (!IsTalentUnlocked(prereq.talentId))
                {
                    Debug.LogWarning("Cannot purchase '" + talentToPurchase.talentName + "'. Prerequisite '" + prereq.talentName + "' is not unlocked.");
                    return;
                }
            }

            // 3. Check cost
            int currentCrystals = PlayerSave.GetCurrency(SoulCrystalCurrencyId);
            if (currentCrystals < talentToPurchase.cost)
            {
                Debug.LogWarning("Not enough Soul Crystals to purchase '" + talentToPurchase.talentName + "'.");
                return;
            }

            // 4. Process purchase
            PlayerSave.SetCurrency(SoulCrystalCurrencyId, currentCrystals - talentToPurchase.cost);
            UnlockTalent(talentToPurchase.talentId);

            Debug.Log("Successfully purchased talent: " + talentToPurchase.talentName);

            // 5. Update UI
            UpdateCurrencyDisplay();
            // You would also update the UI state of the talent button here (e.g., show it as 'unlocked').
        }

        /// <summary>
        /// Checks if a talent is unlocked in PlayerSave.
        /// </summary>
        private bool IsTalentUnlocked(string talentId)
        {
            return PlayerSave.GetUnlockedTalents().Contains(talentId);
        }

        /// <summary>
        /// Saves a talent as unlocked in PlayerSave.
        /// </summary>
        private void UnlockTalent(string talentId)
        {
            List<string> unlockedTalents = PlayerSave.GetUnlockedTalents();
            if (!unlockedTalents.Contains(talentId))
            {
                unlockedTalents.Add(talentId);
                PlayerSave.SetUnlockedTalents(unlockedTalents);
            }
        }
    }
}
