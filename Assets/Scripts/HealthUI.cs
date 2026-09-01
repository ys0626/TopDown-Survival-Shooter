using UnityEngine.UI;
using UnityEngine;

public class HealthUI : MonoBehaviour
{
    Image hpImage; // 체력바 이미지 컴포넌트 참조
    PlayerMovement playerMovement; // 플레이어의 체력 정보를 가져오기 위한 참조
    float playerMaxHP; // 플레이어의 최대 체력
    float playerCurrHP; // 플레이어의 현재 체력
    GameManager gm;

    void Start()
    {
        hpImage = GetComponent<Image>(); // 이미지 컴포넌트 찾기
        playerMovement = GetComponentInParent<PlayerMovement>(); // 부모 오브젝트에서 PlayerMovement 찾기
        if (playerMovement == null)
        {
            Debug.LogError("[HealthUI] PlayerMovement 컴포넌트를 찾지 못했습니다. 플레이어에 PlayerMovement가 있는지 확인하세요.");
            enabled = false;
            return;
        }
        playerMaxHP = playerMovement.GetMaxHP(); // 최대 체력 저장
        playerCurrHP = playerMaxHP; // 초기 현재 체력은 최대 체력과 동일
        gm = GameManager.instance;
    }

    void Update()
    {
        // 게임 오버 상태가 아니면 현재 체력을 가져오고, 오버면 0으로 설정
        if (gm.isOver == false)
        {
            playerCurrHP = playerMovement != null ? playerMovement.GetHP() : 0;
        }
        else
        {
            playerCurrHP = 0;
        }

        float toFill = playerMaxHP > 0 ? (playerCurrHP / playerMaxHP) : 0f;

        hpImage.fillAmount = Mathf.Clamp01(toFill); // 0~1 사이로 값 제한
    }
}
