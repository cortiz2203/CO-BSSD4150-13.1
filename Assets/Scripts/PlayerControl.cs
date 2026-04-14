using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [SerializeField]
    private float m_Speed = 5f;
    private Rigidbody2D m_Rigidbody;

    void Start()
    {
        m_Rigidbody = GetComponent<Rigidbody2D>();
    }

 
private void Update()
    {
    }

    void FixedUpdate()
    {
        float h = Input.GetAxis("Horizontal");
        //float v = Input.GetAxis("Vertical");
        //Store user input as a movement vector
        Vector3 input = new Vector3(h, -1, 0);

        //Apply the movement vector to the current position, which is
        //multiplied by DeltaTime and speed for a smooth MovePosition
        m_Rigidbody.MovePosition(transform.position + input * Time.fixedDeltaTime * m_Speed);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {

    }
}
