using System.Collections;
using UnityEngine;

public class Levitation : MonoBehaviour
{
    [SerializeField] float force = 1400;
    Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(cooldown(10f));
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        rb.AddForce(Vector2.up * force * Time.deltaTime);
    }
    IEnumerator cooldown(float time)
    {
        yield return new WaitForSeconds(time);
        Destroy(this);
    }
}
