using UnityEngine;

public class PlayerSkillManager : MonoBehaviour
{
    PlayerMovement playerMovement;

    void Awake()
    {
        playerMovement = GetComponent<PlayerMovement>();
    }

    public void ApplySkill(SkillData skill)
    {
        if (skill == null || playerMovement == null) return;

        switch (skill.effectType)
        {
            case SkillEffectType.IncreaseMaxHealth:
                playerMovement.IncreaseMaxHealth((int)skill.value);
                break;
            case SkillEffectType.PierceOnce:
                playerMovement.AddBulletPierce((int)skill.value);
                break;
            case SkillEffectType.IncreaseBulletSize:
                playerMovement.IncreaseBulletSize(skill.value);
                break;
        }
    }
}
