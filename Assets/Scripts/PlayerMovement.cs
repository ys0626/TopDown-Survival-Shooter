using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    Rigidbody2D myRigid;
    float movePower;

    float shootCoolTime;
    float shootElapsedTime;

    public GameObject playerBullet;
    public GameObject playerMuzzle;
    public float bulletSpeed = 10f;

    public int bulletPierceCount = 0; // 관통 가능 횟수 (스킬로 누적)
    public float bulletSizeMultiplier = 1f;

    private Vector2 inputVec;
    private Vector2 lookVec;

    Animator animator;

    private int facingright;
    private int playerHealth;
    private int maxPlayerHealth = 100;

    private Camera mainCamera;
    private SpriteRenderer spriteRenderer;

    AudioSource audioSource;


    void Start()
    {
        myRigid = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        movePower = 5.0f;
        shootCoolTime = 0.3f;
        shootElapsedTime = shootCoolTime;

        facingright = 1;
        playerHealth = maxPlayerHealth;

        mainCamera = Camera.main;
        audioSource = GetComponent<AudioSource>();
        audioSource.volume = 0.5f;
    }

    void Update()
    {
        if (GameManager.instance.isPause || GameManager.instance.isOver || GameManager.instance.isClear || GameManager.instance.isSkillSelecting)
            return;

        shootElapsedTime += Time.deltaTime;

        // 플레이어가 이동 중인지 여부를 애니메이터에 전달
        bool isMoving = inputVec != Vector2.zero;
        animator?.SetBool("isMoving", isMoving);

        // 플레이어가 바라보는 방향에 따라 스프라이트를 뒤집기
        if (spriteRenderer != null)
        {
            if (Mathf.Abs(lookVec.x) > 0.01f)
            {
                bool shouldFlip = lookVec.x < 0f;
                transform.rotation = shouldFlip ? Quaternion.Euler(0, 180, 0) : Quaternion.Euler(0, 0, 0);
                facingright = shouldFlip ? -1 : 1;
            }
            else if (Mathf.Abs(inputVec.x) > 0.01f)
            {
                bool shouldFlip = inputVec.x < 0f;
                transform.rotation = shouldFlip ? Quaternion.Euler(0, 180, 0) : Quaternion.Euler(0, 0, 0);
                facingright = shouldFlip ? -1 : 1;
            }
        }
    }

    private void FixedUpdate()
    {
        // 안정적인 이동을 위해 FixedUpdate에서 이동 처리
        myRigid.linearVelocity = inputVec * movePower;
    }

    public void OnMove(InputValue value)
    {
        inputVec = value.Get<Vector2>().normalized;
    }

    public void OnShoot(InputValue value)
    {
        bool canAct = !(GameManager.instance.isPause || GameManager.instance.isOver || GameManager.instance.isClear || GameManager.instance.isSkillSelecting);
        if (canAct && shootElapsedTime >= shootCoolTime)
        {
            Shoot();
        }
    }

    public void OnLook(InputValue value)
    {
        lookVec = value.Get<Vector2>();
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
            if (mainCamera == null) return;
        }

        Vector2 worldPos = mainCamera.ScreenToWorldPoint(lookVec);
        lookVec = (worldPos - (Vector2)transform.position).normalized;
    }

    private void LateUpdate() // 카메라 위치를 플레이어 위치에 맞게 업데이트
    {
        if (GameManager.instance.isPause || GameManager.instance.isOver || GameManager.instance.isClear || GameManager.instance.isSkillSelecting)
            return;

        mainCamera.transform.position = new Vector3(transform.position.x, transform.position.y, -10);
    }

    public void TakeDamage(int damage)
    {
        playerHealth -= damage;
        if (playerHealth <= 0)
        {
            Debug.Log("Player Dead");
            if (GameManager.instance != null)
            {
                GameManager.instance.GameOver();
            }
            Destroy(gameObject);
        }
    }

    public void IncreaseHealth(int health)
    {
        playerHealth += health;
        if (playerHealth >= maxPlayerHealth)
        {
            playerHealth = maxPlayerHealth;
        }
    }

    public void IncreaseMaxHealth(int amount)
    {
        maxPlayerHealth += amount;
        playerHealth += amount; // 최대 체력 증가 시 현재 체력도 함께 증가하도록 수정
    }

    public void AddBulletPierce(int amount) // 관통 횟수 누적
    {
        bulletPierceCount += amount;
    }

    public void IncreaseBulletSize(float multiplier) // 총알 크기 증가
    {
        bulletSizeMultiplier *= multiplier;
    }

    public int GetHP()
    {
        return playerHealth;
    }

    public int GetMaxHP()
    {
        return maxPlayerHealth;
    }

    void Shoot()
    {
        animator?.SetTrigger("isShoot");
        Vector2 fireDir = lookVec;
        if (fireDir == Vector2.zero)
        {
            fireDir = new Vector2(facingright, 0);
        }

        GameObject bullet;
        bullet = Instantiate(playerBullet, playerMuzzle.transform.position, Quaternion.identity);
        bullet.transform.localScale *= bulletSizeMultiplier;

        BulletController bulletController = bullet.GetComponent<BulletController>();
        if (bulletController != null)
        {
            bulletController.pierceCount = bulletPierceCount;
        }

        Rigidbody2D bulletRigid = bullet.GetComponent<Rigidbody2D>();
        bulletRigid.linearVelocity = fireDir * bulletSpeed;
        shootElapsedTime = 0f;
        audioSource.Play();
    }
}
