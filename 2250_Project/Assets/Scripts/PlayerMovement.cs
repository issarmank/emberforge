using UnityEngine; 
  
public class PlayerMovement : MonoBehaviour 
{ 
    public float speed = 5f; 
    public float jumpForce = 7f; 
    private Rigidbody rb; 
    private bool isGrounded; 
  
    void Start() 
    { 
        rb = GetComponent<Rigidbody>(); 
    } 
  
    void Update() 
    { 
        float moveX = Input.GetAxis("Horizontal"); 
        float moveZ = Input.GetAxis("Vertical"); 
  
        Vector3 movement = new Vector3(moveX, 0, moveZ) * speed * Time.deltaTime; 
        transform.Translate(movement, Space.Self); 
  
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded) 
        { 
            Jump(); 
        } 
    } 
  
    void Jump() 
    { 
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse); 
        isGrounded = false; 
    } 
  
    void OnCollisionEnter(Collision collision) 
    { 
        if (collision.gameObject.CompareTag("Ground")) 
        { 
            isGrounded = true; 
        } 
    } 
} 
