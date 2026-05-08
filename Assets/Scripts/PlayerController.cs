using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour

{

    public PlayerController controller;
    public float thrust = 1.0f;
    public Rigidbody rb; 

    void Controller()
    {
    controller = GetComponent<PlayerController>();
    controller.stepOffset = 0.5f;
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
    {
        rb = ObtenerComponente< Rigidbody >();
        rb.AddForce(0, 0, empuje, ForceMode.Impulse );
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
