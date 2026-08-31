using UnityEngine.UI;
using UnityEngine;

public class HealthUI : MonoBehaviour
{
    Image hpImage; //이미지 컴포넌트 담을 변수
    PlayerMovement playerMovement; //플레이어의 체력 정보를 가져오기 위한 변수    
    float playerMaxHP; //플레이어의 최대 체력을 담을 변수
    float playerCurrHP; //플레이어의 현재 체력 담을 변수
    GameManager gm;

    void Start()
    {
        hpImage = GetComponent<Image>(); //이미지 컴포넌트 담기
        playerMovement = GetComponentInParent<PlayerMovement>(); //부모 오브젝트에서 PlayerMovement 컴포넌트 찾기
        if (playerMovement == null)
        {
            Debug.LogError("[HealthUI] PlayerMovement 컴포넌트를 찾지 못했습니다. 플레이어에 PlayerMovement가 있는지 확인하세요.");
            enabled = false;
            return;
        }
        playerMaxHP = playerMovement.GetMaxHP(); //최대 체력 담아두기
        Debug.Log($"[HealthUI] 플레이어 최대 체력: {playerMaxHP}");
        playerCurrHP = playerMaxHP; //초기 현재 체력은 최대 체력과 동일
        Debug.Log($"[HealthUI] 초기 플레이어 체력: {playerCurrHP}");
        gm = GameManager.instance;
    }

    void Update()
    {
        //게임이 진행중이면 현재 체력을 가져오고 아니면 0으로 설정
        if (gm.isOver == false)
        {
            playerCurrHP = playerMovement != null ? playerMovement.GetHP() : 0;
        }
        else
        {
            playerCurrHP = 0;
        }

        float toFill = playerMaxHP > 0 ? (playerCurrHP / playerMaxHP) : 0f;

        hpImage.fillAmount = Mathf.Clamp01(toFill); //주어진 값이 0과 1 사이로 제한되도록 설정
    }
}
