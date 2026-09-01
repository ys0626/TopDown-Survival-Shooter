using UnityEngine;

// 플레이어가 닿으면 스킬 선택 UI를 열어주는 아이템
public class SkillItem : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (SkillSelectionUI.instance != null)
            {
                SkillSelectionUI.instance.Open();
            }
            Destroy(gameObject);
        }
    }
}
