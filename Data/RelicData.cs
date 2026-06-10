using UnityEngine;

namespace Project.Data
{
    /// <summary>
    /// Define una Reliquia (especialización de clase).
    /// Crear via: Assets → Create → PlatformGame → Relic Data
    ///
    /// Las Reliquias modifican habilidades, elemento y apariencia del personaje (Sprint 5).
    /// Ejemplo: Guerrero → Berserker, Caballero Sagrado, Señor de la Guerra.
    /// </summary>
    [CreateAssetMenu(fileName = "RelicData", menuName = "PlatformGame/Relic Data")]
    public class RelicData : ScriptableObject
    {
        [Header("Identidad")]
        public string RelicId   = "relic_001";
        public string RelicName = "Berserker";
        [TextArea] public string Description = "";
        public Sprite Icon;

        [Header("Requisitos")]
        public string RequiredClass = "Warrior";
        public int    RequiredLevel = 20;

        [Header("Elemento")]
        public ElementType Element = ElementType.Fire;

        [Header("Modificadores de Stats")]
        public float AttackMultiplier  = 1f;
        public float DefenseMultiplier = 1f;
        public float SpeedMultiplier   = 1f;

        [Header("Habilidades Desbloqueadas")]
        public SkillData[] UnlockedSkills;
    }
}
