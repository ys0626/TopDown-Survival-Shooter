using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SkillSelectionUI : MonoBehaviour
{
    public static SkillSelectionUI instance;

    public GameObject panel;
    public Button[] optionButtons;      // 크기 2
    public TextMeshProUGUI[] optionNameTexts;   // 크기 2
    public TextMeshProUGUI[] optionDescTexts;   // 크기 2

    public SkillData[] allSkills;       // 모든 스킬 데이터 배열
    public PlayerSkillManager playerSkillManager;

    private SkillData[] currentOptions;

    void Awake()
    {
        instance = this;
        if (panel != null) panel.SetActive(false);
    }

    public void Open()
    {
        if (allSkills == null || allSkills.Length == 0) return;

        currentOptions = PickTwoRandomSkills();
        if (currentOptions == null) return;

        for (int i = 0; i < optionButtons.Length; i++)
        {
            SkillData skill = currentOptions[i];
            optionNameTexts[i].text = skill.skillName;
            optionDescTexts[i].text = skill.description;

            int capturedIndex = i;
            optionButtons[i].onClick.RemoveAllListeners();
            optionButtons[i].onClick.AddListener(() => Select(capturedIndex));
        }

        GameManager.instance.isSkillSelecting = true;
        Time.timeScale = 0f;
        panel.SetActive(true);
    }

    private void Select(int index)
    {
        if (playerSkillManager != null && currentOptions != null)
        {
            playerSkillManager.ApplySkill(currentOptions[index]);
        }

        panel.SetActive(false);
        GameManager.instance.isSkillSelecting = false;
        Time.timeScale = 1f;
    }

    private SkillData[] PickTwoRandomSkills()
    {
        if (allSkills.Length < 2)
        {
            // 스킬 풀이 2개 미만인 경우, 중복된 스킬을 반환
            return new SkillData[] { allSkills[0], allSkills[0] };
        }

        int firstIndex = Random.Range(0, allSkills.Length);
        int secondIndex;
        do
        {
            secondIndex = Random.Range(0, allSkills.Length);
        } while (secondIndex == firstIndex);

        return new SkillData[] { allSkills[firstIndex], allSkills[secondIndex] };
    }
}
