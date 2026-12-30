using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

public class PotionLeviation : MonoBehaviour
{
    [SerializeField] private AudioClip crashSoundClip;
    private AudioSource SourceAudio;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SourceAudio = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.GetComponent<Rigidbody2D>() != null)
        {
            collision.gameObject.AddComponent<Levitation>();

        }
        
        Destroy(gameObject);
    }

}
    

