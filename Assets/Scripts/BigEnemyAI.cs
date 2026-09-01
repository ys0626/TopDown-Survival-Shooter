using GLTFast.Schema;
using UnityEngine;

public class BigEnemyAI : MonoBehaviour
{
    Rigidbody2D enemyRigid;
    Vector2 moveDirection;
    GameObject playerInfo;
    Transform playerTransform;

    public float moveSpeed;
    Animator animator;

    bool isDead = false;

    void Start()
    {
        enemyRigid = GetComponent<Rigidbody2D>();
        playerInfo = GameObject.FindWithTag("Player");
        animator = GetComponent<Animator>();

        moveSpeed = 3f;

        if (playerInfo != null)
        {
            playerTransform = playerInfo.transform;
        }
    }

    private void FixedUpdate() // 이동 업데이트
    {
        if (isDead)
        {
            enemyRigid.linearVelocity = Vector2.zero;
            return;
        }
        // 플레이어를 찾지 못했으면 다시 찾기 시도
        if (playerTransform == null)
        {
            playerInfo = GameObject.FindWithTag("Player");
            if (playerInfo != null)
                playerTransform = playerInfo.transform;
            else
            {
                enemyRigid.linearVelocity = Vector2.zero;
                return;
            }
        }

        // 플레이어 위치를 매 FixedUpdate마다 계산해서 이동방향 갱신
        moveDirection = (playerTransform.position - transform.position).normalized;
        enemyRigid.linearVelocity = moveDirection * moveSpeed;

        if (moveDirection.x > 0)
            transform.rotation = Quaternion.Euler(0, 180, 0); // 오른쪽 바라보기
        else if (moveDirection.x < 0)
            transform.rotation = Quaternion.Euler(0, 0, 0); // 왼쪽 바라보기
    }

    private void OnCollisionEnter2D(Collision2D collision)
    { 
        if (collision.gameObject.tag == "Player")
        {
            // 플레이어에게 데미지 주기
            PlayerMovement playerMovement = collision.gameObject.GetComponent<PlayerMovement>();
            if (playerMovement != null)
            {
                playerMovement.TakeDamage(5); // 5 데미지 주기
                Destroy(gameObject); // 적 파괴
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Bullet")
        {
            // 총알에 맞으면 그 자리에서 멈추고 죽는 애니메이션 재생 후 파괴
            isDead = true;
            enemyRigid.linearVelocity = Vector2.zero; // 멈추기
            animator?.SetTrigger("isDead");
            Destroy(gameObject,0.5f); // 0.5초 후 파괴
            GameManager.instance.playerScore += 1; // 킬 스코어 증가
        }
    }
}
