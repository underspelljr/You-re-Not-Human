using UnityEngine;

public class movement : MonoBehaviour
{
    public Rigidbody2D rb;
    public Vector2 move;
    public float movespeed;
    public Animator catanim;
    public bool isMoving;


    public Transform cameraT;
    public Camera Main;
    void Start()
    {
        
    }
    void Update()
    {
        move.x = Input.GetAxisRaw("Horizontal");
        move.y = Input.GetAxisRaw("Vertical");

        if (move.x == 0 && move.y == 0)
        {
            isMoving = false;
        }
        else { isMoving = true;}

        if(move.x !=0 && move.y != 0)
        {
            movespeed = 3f;
        }
        else { movespeed = 4; }

        if (move.y > 0.99 && Time.timeScale != 0f)
        {
            catanim.SetBool("IdleFront", false);
            catanim.SetBool("IdleBack", true);
            catanim.SetBool("IdleLeft", false);
            catanim.SetBool("IdleRight", false);
        }
        else { catanim.SetBool("IdleBack", false); }
        if (move.y < -0.99 && Time.timeScale != 0f)
        {
            catanim.SetBool("IdleFront", true);
            catanim.SetBool("IdleBack", false);
            catanim.SetBool("IdleLeft", false);
            catanim.SetBool("IdleRight", false);
        }
        else { catanim.SetBool("IdleFront", false); }
        if (move.x > 0.99 && Time.timeScale != 0f)
        {
            catanim.SetBool("IdleFront", false);
            catanim.SetBool("IdleBack", false);
            catanim.SetBool("IdleLeft", false);
            catanim.SetBool("IdleRight", true);
        }
        else { catanim.SetBool("IdleRight", false); }
        if (move.x < -0.99 && Time.timeScale != 0f)
        {
            catanim.SetBool("IdleFront", false);
            catanim.SetBool("IdleBack", false);
            catanim.SetBool("IdleLeft", true);
            catanim.SetBool("IdleRight", false);
        }
        else { catanim.SetBool("IdleLeft", false); }
    }
    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Hallway Trigger")
        {
            cameraT.transform.position = new Vector3(17.3f, 0, -10f);
            transform.position = new Vector3(13, -0.34f, -0.1032128f);
            Main.orthographicSize = 8.04f;
        }
        if (other.gameObject.tag == "Office Trigger")
        {
            cameraT.transform.position = new Vector3(-12.31f, 0.81f, -10f);
            transform.position = new Vector3(-1.4f, -0.3f, -0.1032128f);
            Main.orthographicSize = 6.65f;
        }
        if (other.gameObject.tag == "HallwayMid Trigger")
        {
            cameraT.transform.position = new Vector3(27.07f, -21, -10f);
            transform.position = new Vector3(rb.position.x, rb.position.y - 4f, -0.1032128f);
            Main.orthographicSize = 10;
        }
        if (other.gameObject.tag == "HallwayTop Trigger")
        {
            cameraT.transform.position = new Vector3(17.3f, 0, -10f);
            transform.position = new Vector3(rb.position.x, rb.position.y + 4f, -0.1032128f);
            Main.orthographicSize = 8.04f;
        }
        if (other.gameObject.tag == "Living Room Trigger")
        {
            cameraT.transform.position = new Vector3(-15.21f, -24.6f, -10f);
            transform.position = new Vector3(-1.5f, -19, -0.1032128f);
            Main.orthographicSize = 14.19258f;
        }
        if (other.gameObject.tag == "LRHallway")
        {
            cameraT.transform.position = new Vector3(27.07f, -21, -10f);
            transform.position = new Vector3(13.24f, -19.53f, -0.1032128f);
            Main.orthographicSize = 10f;
        }

    }
    private void FixedUpdate()
    {
        rb.MovePosition(rb.position + move * movespeed * Time.deltaTime);
    }
}
