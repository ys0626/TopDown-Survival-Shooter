using UnityEngine;

public class SoundManager : MonoBehaviour
{
    AudioSource audioSource; // 오디오소스 참조

    void Start()
    {
        audioSource = GetComponent<AudioSource>(); // 오디오소스 컴포넌트 얻기
        audioSource.loop = true; // 반복재생 설정
    }

    void Update()
    {

    }
}
