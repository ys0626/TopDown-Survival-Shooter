using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Rendering.DebugUI;
using UnityEngine.Events;

public class PlayerMovement : MonoBehaviour
{
    Rigidbody2D myRigid;
    float movePower;

    float shootCoolTime;
    float shootElapsedTime;

    public GameObject playerBullet;
    public GameObject playerMuzzle;
    public float bulletSpeed = 10f;

    private Vector2 inputVec;
    private Vector2 lookVec;
    private Vector3 moveDirection;
    Animator animator;

    private int facingright;
    private int playerHealth;
    private int maxPlayerHealth = 100;

    private Camera mainCamera;
    private SpriteRenderer spriteRenderer;

    AudioSource audioSource;
    public AudioClip shootSound;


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
        if (GameManager.instance.isPause || GameManager.instance.isOver || GameManager.instance.isClear)
            return;

        shootElapsedTime += Time.deltaTime;

        // �ִϸ��̼� ó��
        bool isMoving = inputVec != Vector2.zero;
        animator?.SetBool("isMoving", isMoving);

        // �¿� ���� ó��: ���콺(lookVec)�� x���� �켱 ���, ������ ���� �Է�(inputVec.x)���� ó��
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
        // ���� ��� �̵��� FixedUpdate���� ó��
        myRigid.linearVelocity = inputVec * movePower;
    }

    public void OnMove(InputValue value)
    {
        inputVec = value.Get<Vector2>().normalized;
        // moveDirection�� z�� 0���� ���� (3D ȸ������ ���� ������ ����)
        moveDirection = new Vector3(inputVec.x, inputVec.y, 0);
    }

    public void OnShoot(InputValue value)
    {
        if (shootElapsedTime >= shootCoolTime)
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

    private void LateUpdate() // ī�޶� ��ġ�� �÷��̾� ��ġ�� �°� ������Ʈ
    {
        if (GameManager.instance.isPause || GameManager.instance.isOver || GameManager.instance.isClear)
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
        Rigidbody2D bulletRigid = bullet.GetComponent<Rigidbody2D>();
        bulletRigid.linearVelocity = fireDir * bulletSpeed;
        shootElapsedTime = 0f;
        audioSource.Play();
    }
}
