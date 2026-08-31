using UnityEngine;

public class SoundManager : MonoBehaviour
{
    AudioSource audioSource; //오디오소스 담을 변수

    void Start()
    {
        audioSource = GetComponent<AudioSource>(); //실제 오디오컴포넌트 담기
        audioSource.loop = true; //반복을 참으로
    }

    void Update()
    {

    }
}
