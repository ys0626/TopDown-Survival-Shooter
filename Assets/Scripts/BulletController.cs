using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletController : MonoBehaviour
{
    public Rigidbody2D bulletRigid;

    public float lifetime;

    AudioSource soundManagerAudioSource;
    public AudioClip deadSound;

    void Start()
    {
        lifetime = 0.5f; //0.5ÃÊ µ¿¾È »ýÁ¸
        Destroy(gameObject, lifetime);
        soundManagerAudioSource = GameObject.Find("SoundManager").GetComponent<AudioSource>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Enemy") //collision.CompareTag("Enemy") µµ °¡´É
        {
            Destroy(gameObject); //ÃÑ¾Ë ÆÄ±«
            soundManagerAudioSource.PlayOneShot(deadSound, 0.5f);
        }

        if (collision.CompareTag("Wall"))
        {
            Destroy(gameObject); //ÃÑ¾Ë ÆÄ±«
        }
    }
}
