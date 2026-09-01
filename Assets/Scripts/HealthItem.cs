using UnityEngine;

// 플레이어가 닿으면 체력을 회복시키는 아이템
public class HealthItem : MonoBehaviour
{
    public int healAmount = 10;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerMovement playerMovement = collision.gameObject.GetComponent<PlayerMovement>();
            if (playerMovement != null)
            {
                playerMovement.IncreaseHealth(healAmount);
                Destroy(gameObject);
            }
        }
    }
}
