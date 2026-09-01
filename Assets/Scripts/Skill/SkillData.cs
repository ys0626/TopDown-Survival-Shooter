using UnityEngine;

public enum SkillEffectType
{
    IncreaseMaxHealth,
    PierceOnce,
    IncreaseBulletSize
}

[CreateAssetMenu(menuName = "Skills/Skill Data")]
public class SkillData : ScriptableObject
{
    public string skillName;
    [TextArea] public string description;
    public SkillEffectType effectType;
    public float value; // 스킬 효과 수치 (체력회복량, 배율 등) 해석
}
