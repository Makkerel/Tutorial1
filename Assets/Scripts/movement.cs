using UnityEngine;
using UnityEngine.InputSystem;

public class movement : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private float jump_force = 5f;
    private Rigidbody rb;

    private NewInput inputControls;
    
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        inputControls = new NewInput();
        inputControls.Enable();
        inputControls.PlayerMap.Jump.performed += Onjump;

    }

    private void Onjump(InputAction.CallbackContext context)
    {
        rb.AddForce(jump_force * Vector3.up, ForceMode.Impulse);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 input = inputControls.PlayerMap.Move.ReadValue<Vector2>();
        Vector3 dir = new Vector3(input.x, 0, input.y);
        Vector3 velocity = dir * speed;
        transform.position += velocity * Time.deltaTime;

    }
}
