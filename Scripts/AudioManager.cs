using Unity.VisualScripting;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] AudioClip[] aClips;
    AudioSource aSource;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        aSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void GameSound(int num)
    {
        aSource.PlayOneShot(aClips[num]);
    }
}
