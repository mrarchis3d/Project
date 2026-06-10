using System.Collections.Generic;
using UnityEngine;
using Project.Data;

namespace Project.Features.Skills
{
    /// <summary>
    /// Gestiona las habilidades disponibles y activas del jugador.
    /// Sprint 4: se puebla según la clase seleccionada.
    /// Sprint 5: se amplía con las habilidades de la Reliquia.
    /// </summary>
    public class SkillHandler : MonoBehaviour
    {
        private readonly List<SkillData> _learnedSkills = new();
        private readonly Dictionary<string, float> _cooldowns = new();

        // ── API Pública ───────────────────────────────────────────────────────

        public void LearnSkill(SkillData skill)
        {
            if (skill == null || HasSkill(skill.SkillId)) return;
            _learnedSkills.Add(skill);
            _cooldowns[skill.SkillId] = 0f;
            Debug.Log($"[Skills] Aprendida: {skill.SkillName}");
        }

        public bool UseSkill(string skillId, out SkillData usedSkill)
        {
            usedSkill = _learnedSkills.Find(s => s.SkillId == skillId);
            if (usedSkill == null)                          return false;
            if (IsOnCooldown(skillId))                      return false;
            if (usedSkill.Type != SkillType.Active)         return false;

            _cooldowns[skillId] = usedSkill.Cooldown;
            Debug.Log($"[Skills] Usando: {usedSkill.SkillName}");
            // TODO Sprint 4: ejecutar efecto de la habilidad
            return true;
        }

        public bool HasSkill(string skillId)  => _learnedSkills.Exists(s => s.SkillId == skillId);
        public bool IsOnCooldown(string skillId) => _cooldowns.TryGetValue(skillId, out float t) && t > 0f;
        public SkillData[] GetLearnedSkills() => _learnedSkills.ToArray();

        private void Update()
        {
            // Reducir cooldowns
            var keys = new List<string>(_cooldowns.Keys);
            foreach (var key in keys)
            {
                if (_cooldowns[key] > 0f)
                    _cooldowns[key] -= Time.deltaTime;
            }
        }
    }
}
