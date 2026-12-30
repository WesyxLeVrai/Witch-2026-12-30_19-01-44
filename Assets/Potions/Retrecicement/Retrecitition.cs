using System.Collections;
using UnityEngine;

public class Retrecitition : MonoBehaviour
{
    Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameObject.transform.localScale = Vector3.one /  2;
        rb = gameObject.GetComponent<Rigidbody2D>();
        rb.mass /= 2;
        StartCoroutine(cooldown(10));
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    IEnumerator cooldown(float time)
    {
        yield return new WaitForSeconds(time);
        gameObject.transform.localScale = Vector3.one;
        rb.mass *= 2;
        Destroy(this);
    }
}
