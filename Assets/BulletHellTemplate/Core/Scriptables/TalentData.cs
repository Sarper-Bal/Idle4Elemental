using UnityEngine;
using System.Collections.Generic;

namespace BulletHellTemplate
{
    /// <summary>
    /// Defines how a talent modifies a stat.
    /// Flat: Adds a fixed value (e.g., +10 HP).
    /// Percent: Adds a percentage of the base stat (e.g., +0.05 for +5% Damage).
    /// </summary>
    public enum TalentModificationType
    {
        Flat,
        Percent
    }

    /// <summary>
    /// ScriptableObject to define a single talent in the meta-progression talent tree.
    /// </summary>
    [CreateAssetMenu(fileName = "NewTalentData", menuName = "BulletHellTemplate/Talent Tree/Talent Data", order = 60)]
    public class TalentData : ScriptableObject
    {
        [Header("Talent Details")]
        [Tooltip("Unique identifier for the talent (e.g., 'HP_UPGRADE_1').")]
        public string talentId;

        [Tooltip("Display name of the talent.")]
        public string talentName;

        [TextArea]
        [Tooltip("Description of what the talent does.")]
        public string talentDescription;

        [Tooltip("Icon for the talent in the UI.")]
        public Sprite icon;

        [Tooltip("Cost of the talent in the meta-currency (e.g., Soul Crystals).")]
        public int cost;

        [Header("Talent Effect")]
        [Tooltip("The character stat this talent modifies.")]
        public StatType statToModify;

        [Tooltip("How the stat is modified: Flat value or Percentage.")]
        public TalentModificationType modificationType;

        [Tooltip("The value of the modification (e.g., 10 for +10 HP, or 0.05 for +5%).")]
        public float modificationValue;

        [Header("Tree Structure")]
        [Tooltip("List of talents that must be unlocked before this one can be purchased.")]
        public List<TalentData> prerequisites;
    }
}
