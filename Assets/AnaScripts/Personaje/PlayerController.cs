using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;


public class PlayerController : MonoBehaviour
{
    private float speed = 5f;
    private float turnSpeed = 720f;
    public InputAction walkAction;
    public InputAction jumpAction;
    public InputAction InteractAction;
    public InputAction shootAction;
    public GameObject cutleryPrefab;
    private Rigidbody rb;
    private float jumpForce = 50;
    private float gravityModifier = 10;
    public bool isOnGround;
    public bool isOnPuddle;
    public Transform cameraTransform;
    private Camera mainCam;
    public float freshness = 100;
    float contactTimer = 0; //tracks the time player is contact with Puddles.
    private float spawnForwardOffset = 5; // this prevents prefab to be created inside player's body. 
    public Slider freshnessSlider;
    public GameObject puddles;
    public int spoons = 0;
    public int forks = 0;
    public int knive = 0;

    private void Start()
    {

        rb = GetComponent<Rigidbody>();
        walkAction.Enable();
        jumpAction.Enable();
        Physics.gravity *= gravityModifier;
        InteractAction.Enable();
        shootAction.Enable();

        mainCam = cameraTransform.GetComponent<Camera>();

    }

    void Update()
    {
        Walk(); //59
        Jump(); //85
        Shot(); //138
        Interact(); //168

        //decreses freshness 0.3 per second. 
        freshness -= 0.3f * Time.deltaTime;
        freshness = Mathf.Max(0f, freshness);

        //Updates freshness Bar
        if (freshnessSlider.value != freshness)
        {
            freshnessSlider.value = freshness;
        }

    }

    void Walk()
    {
        Vector2 input = walkAction.ReadValue<Vector2>();

        //Get the axes from camera.
        Vector3 camForward = cameraTransform.forward;
        Vector3 camRight = cameraTransform.right;
        camForward.y = 0f;
        camRight.y = 0f;

        //combines input and camera direction.
        Vector3 direction = camForward * input.y + camRight * input.x;

        //move and rotate player. 
        if (direction.sqrMagnitude > 0)
        {
            // Moves player.
            transform.Translate(direction * speed * Time.deltaTime, Space.World);

            // Rotates player 
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
        }

    }

    void Jump()
    {
        if (isOnGround && jumpAction.triggered)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isOnGround = false;
        }
    }

    //Cheks if player is on ground to prevent it from double jumping. 
    private void OnCollisionEnter (Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isOnGround = true;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        PuddleStay(other);
    }

    private void PuddleStay(Collider other)
    {
        // If player is coliding with something different than a Puddle, return.
        if (!other.CompareTag("Puddle")) return;

        //If player is in contact with the puddle stop calling this method every frame. 
        if (isOnPuddle) return;

        contactTimer += Time.deltaTime;

        //if player stays there for more than 2 seconds, restores freshness and destroys puddle. 
        if (contactTimer > 2)
        {
            freshness = Mathf.Min(freshness + 25, 100);
            contactTimer = 0f;
            isOnPuddle = false;
            Destroy(other.gameObject);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Puddle")) return;

        isOnPuddle = false;

    }

    //SHOOOOOOOOOOOOOOOOOOOOOOOOT

    void Shot()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Debug.Log("Mouse was clicked");
            Ray cameraRay = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
            Vector3 targetPoint;
            //Debug.DrawRay(ray.origin, ray.direction * 100f, Color.red, 2f);
        

            if (Physics.Raycast(cameraRay, out RaycastHit hit, 100f))
            {
                targetPoint = hit.point;
            }

            else {targetPoint = cameraRay.GetPoint(100f); }

            Vector3 origin = transform.position + Vector3.up * 1f;
            Vector3 direction = (targetPoint - origin).normalized;
            Ray playerRay = new Ray(origin, direction);
            Debug.DrawRay(playerRay.origin, playerRay.direction * 100f, Color.red, 2f);

            Vector3 spawnPos = origin + direction * spawnForwardOffset;

            Instantiate(cutleryPrefab, spawnPos, Quaternion.LookRotation(direction));

        }
    }

    void Interact ()
    {
        //if player is near to the Faucet and press E, then puddles come up. 

        
    }

    private void OnTriggerEnter (Collider other)
    {
        if ((other.gameObject.name == "FaucetColider") && InteractAction.triggered)
        {
            Vector3 newPos = puddles.transform.position;
            newPos.y = -0.32f;
            puddles.transform.position = newPos;
        }
    }


}