using UnityEngine;

public class LimitScript : MonoBehaviour
{
    [SerializeField] private GameObject player;
    [SerializeField] private Transform Spawn;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (player.transform.position.y < transform.position.y)
        {
            
        }
    }
}
