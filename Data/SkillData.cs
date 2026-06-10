using UnityEngine;

namespace Project.Data
{
    /// <summary>
    /// Define una habilidad activa o pasiva del juego.
    /// Crear via: Assets → Create → PlatformGame → Skill Data
    ///
    /// Las habilidades se desbloquean por clase y reliquia (Sprint 4-5).
    /// </summary>
    [CreateAssetMenu(fileName = "SkillData", menuName = "PlatformGame/Skill Data")]
    public class SkillData : ScriptableObject
    {
        [Header("Identidad")]
        public string SkillId   = "skill_001";
        public string SkillName = "Slash";
        [TextArea] public string Description = "";
        public Sprite Icon;

        [Header("Tipo")]
        public SkillType Type = SkillType.Active;

        [Header("Costos")]
        public int   ManaCost    = 0;
        public float Cooldown    = 1f;

        [Header("Daño")]
        public float DamageMultiplier = 1f;
        public bool  IsElemental      = false;
        public ElementType Element    = ElementType.None;

        [Header("Desbloqueo")]
        public string RequiredClass = "";   // vacío = disponible para todos
        public string RequiredRelic = "";   // vacío = no requiere reliquia
        public int    RequiredLevel = 1;
    }

    public enum SkillType
    {
        Active,
        Passive
    }

    public enum ElementType
    {
        None,
        Fire,
        Water,
        Nature,
        Light,
        Darkness
    }
}
