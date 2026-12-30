using UnityEditor;
using UnityEngine;

public class PotionDefaultComportement : MonoBehaviour
{
    [SerializeField] private AudioClip crashSoundClip;
    private AudioSource SourceAudio;
    Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        SourceAudio = GetComponent<AudioSource>();
        rb = GetComponent<Rigidbody2D>();
        rb.AddTorque(Random.Range(0.5f, 1));
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Objet touché : " + collision.gameObject.name);
        Debug.Log("Tag détecté : " + collision.gameObject.tag);
        AudioSource.PlayClipAtPoint(crashSoundClip, transform.position);
        SourceAudio.clip = crashSoundClip;
        SourceAudio.Play();
    }
        
    

}
