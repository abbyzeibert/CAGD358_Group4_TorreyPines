using UnityEngine;

public class SoundEffect : MonoBehaviour
{
    [SerializeField] private AudioSource source;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        source.Play();
    }

    
    void Awake()
    {
        source = GetComponent<AudioSource>();
    }
}
