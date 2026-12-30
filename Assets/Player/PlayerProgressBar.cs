using UnityEngine;

public class PlayerProgressBar : MonoBehaviour
{
    public Transform tr;
    public SpriteRenderer sprite;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (tr.localScale.x >= 1)
        {
            sprite.color = Color.red;
            tr.localScale = new Vector3(1, tr.localScale.y, tr.localScale.z);
        }
        else
        {
            sprite.color= Color.white;
        }
    }
}
