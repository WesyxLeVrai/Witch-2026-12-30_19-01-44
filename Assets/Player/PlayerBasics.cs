using TMPro;
using UnityEngine;

public class PlayerBasics : MonoBehaviour
{
    public TextMeshProUGUI info_potion;
    public GameObject progress_bar;
    public Vector3 offset_spawn;
    public GameObject potion_1;
    public string potion_1_name;
    public int amount_potion_1;
    public GameObject potion_2;
    public string potion_2_name;
    public int amount_potion_2;
    private float strength = 1;
    public float floor_distance = 0.2f;
    Rigidbody2D rb;
    bool is_on_floor = false;
    public float speed = 5f;
    public int direction_x = 1;
    public float jump_velocity = 2f;
    public LayerMask ground;
    public Transform GroundCheck;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    

    

    // Update is called once per frame
    void Update()
    {
        info_potion.text = "["+potion_1_name +" : "+ amount_potion_1.ToString() + "]\n[" + potion_2_name + " : " + amount_potion_2.ToString()+"]";
        if (Input.GetKey(KeyCode.E))
        {
            strength = progress_bar.transform.localScale.x;
            progress_bar.transform.localScale = new Vector3(progress_bar.transform.localScale.x + 0.01f, progress_bar.transform.localScale.y, progress_bar.transform.localScale.z);
            
        }
        if (Input.GetKeyUp(KeyCode.E))
        {
            instant(potion_1, strength);
            progress_bar.transform.localScale = new Vector3(0, progress_bar.transform.localScale.y, progress_bar.transform.localScale.z);
        }
        if (Input.GetKey(KeyCode.R))
        {
            strength = progress_bar.transform.localScale.x;
            progress_bar.transform.localScale = new Vector3(progress_bar.transform.localScale.x + 0.01f, progress_bar.transform.localScale.y, progress_bar.transform.localScale.z);

        }
        if (Input.GetKeyUp(KeyCode.R))
        {
            instant(potion_2, strength);
            progress_bar.transform.localScale = new Vector3(0, progress_bar.transform.localScale.y, progress_bar.transform.localScale.z);
        }
        //Moovement
        if (Input.GetKey(KeyCode.LeftArrow)) 
        {
            direction_x = -1;
            transform.Translate(new Vector3(-speed,0,0) * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.RightArrow))
        {
            direction_x = 1;
            transform.Translate(new Vector3(speed, 0, 0) * Time.deltaTime);
        }
        is_on_floor = Physics2D.OverlapCapsule(GroundCheck.position, new Vector2(0.5f, 0.15f), CapsuleDirection2D.Horizontal,0,ground);
        if (is_on_floor == true && Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForce(Vector2.up * jump_velocity, ForceMode2D.Impulse);
        }
        
    }
    private void instant(GameObject x, float force)
    {
        if (potion_1 == x)
        {
            if (amount_potion_1 <= 0)
            {
                Debug.Log("Not enough");
                return;
            }
            amount_potion_1--;
        }
        if (potion_2 == x)
        {
            if (amount_potion_2 <= 0)
            {
                Debug.Log("Not enough");
                return;
            }
            amount_potion_2--;
        }
        GameObject obj =  Instantiate(x, transform.position + offset_spawn, Quaternion.identity);
        if (obj.GetComponent<Rigidbody2D>() != null)
        {
            Rigidbody2D obj_rb = obj.GetComponent<Rigidbody2D>();
            obj_rb.AddForce(new Vector2(1 * direction_x * force, Mathf.Abs(force)) * 10 , ForceMode2D.Impulse);
            obj.transform.SetParent(null, true);
            force = 1f;
        }
        

    }
}
