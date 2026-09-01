using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletController : MonoBehaviour
{
    public Rigidbody2D bulletRigid;

    public float lifetime;

    AudioSource soundManagerAudioSource;
    public AudioClip deadSound;

    public int pierceCount = 0; // 관통 가능 횟수 (스킬로 누적됨)

    void Start()
    {
        lifetime = 0.5f; // 0.5초 후 총알 자동 파괴
        Destroy(gameObject, lifetime);
        soundManagerAudioSource = GameObject.Find("SoundManager").GetComponent<AudioSource>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Enemy")
        {
            soundManagerAudioSource.PlayOneShot(deadSound, 0.5f);

            if (pierceCount > 0)
            {
                pierceCount--; // 관통 횟수 1 소모하고 계속 비행
            }
            else
            {
                Destroy(gameObject);
            }
        }

        if (collision.CompareTag("Wall"))
        {
            Destroy(gameObject); // 총알 파괴
        }
    }
}
