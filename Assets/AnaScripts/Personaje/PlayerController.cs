using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.EventSystems;



public class PlayerController : MonoBehaviour
{
    [SerializeField] private GameObject VictoryScreen;
    //Player stats 
    public float freshness = 100;
    private float speed = 5f;
    private float turnSpeed = 720f;
    private float jumpForce = 50;
    private float mesonJumpForce = 25f;
    private float gravityModifier = 10;
    private float throwCooldown = 0.8f;           //Time player has to wait until next throw. 
    private float nextShootTime = 0f;             //moment player will be able to shoot again. 

    public Slider freshnessSlider; //Slider referenced to show player's freshness. 

    //player actions
    public InputAction walkAction;
    public InputAction jumpAction;

    //Game Object references. 
    private GameObject cutleryPrefab; // we will store chosen cutlery in cutlery prefab.
    public GameObject forkPrefab; 
    public GameObject spoonPrefab;
    public GameObject knivePrefab;

    //This bools will hep us to check if player is on ground or puddles, so they can jump or restores freshness. 
    public bool isOnGround;
    public bool isOnPuddle;
    private bool isOnMeson;

    float contactTimer = 0; //tracks the time player is contact with Puddles.

    //Camera we will use for reference for player's movement. 
    public Transform cameraTransform;

    //Cutlery inventory
    public int spoons = 0;
    public int forks = 0;
    public int knive = 0;
    public int selectedCutlery = 0; //  0 = Fork, 1 = Knife, 2 = Spoon  This will help us to know which cutlery player wants to shoot.

    //Stores player's rigid body.
    private Rigidbody rb;
    private Collider playerCollider;

    // this prevents prefab to be created inside player's body. 
    private float spawnForwardOffset = 1.5f;

    private PlayerSounds playerSounds;
    private static Vector3? baseGravity;

    private void Start()
    {
        //Gets sounds script
        playerSounds = GetComponent<PlayerSounds>();

        rb = GetComponent<Rigidbody>();
        playerCollider = GetComponent<Collider>();
        if (!baseGravity.HasValue)
            baseGravity = Physics.gravity;
        Physics.gravity = baseGravity.Value * gravityModifier;

        //Enable player's actions seated on Unity.
        walkAction.Enable();
        jumpAction.Enable();

        IgnoreCeilingObjects();
    }

    private void OnDestroy()
    {
        walkAction.Disable();
        jumpAction.Disable();
    }

    void IgnoreCeilingObjects()
    {
        Collider playerCollider = GetComponent<Collider>();
        if (playerCollider == null) return;

        foreach (GameObject ceilingObj in GameObject.FindGameObjectsWithTag("Techo"))
        {
            foreach (Collider col in ceilingObj.GetComponentsInChildren<Collider>(true))
            {
                Physics.IgnoreCollision(playerCollider, col, true);
            }
        }
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        Freshness(); //Line 67
        Walk(); //Line 80 
        Jump(); //Line 106
        Shoot(); //Line 161
        Death(); // Line 276
    }

    void Freshness ()
    {
        //decreases freshness 0.3 per second. 
        freshness -= 0.3f * Time.deltaTime;
        freshness = Mathf.Max(0f, freshness);

        //Updates freshness Bar
        if (freshnessSlider.value != freshness)
        {
            freshnessSlider.value = freshness;
        }

        //Defeat condition
        if (freshness <= 0)
        {
            Debug.Log("Game Over");
            Time.timeScale = 0f; //Pauses the game.
            VictoryScreen.SetActive(true);
            
        }
    }

    void Walk()
    {
        Vector2 input = walkAction.ReadValue<Vector2>();

        //Get directions from camera.
        Vector3 camForward = cameraTransform.forward;
        Vector3 camRight = cameraTransform.right;
        camForward.y = 0f;
        camRight.y = 0f;

        //combines input and camera direction.
        Vector3 direction = camForward * input.y + camRight * input.x;

        //moves and rotates player. 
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
        //Jump if player is touching ground and spacebar is pressed.
        if (isOnGround && jumpAction.triggered)
        {
            float appliedJumpForce = isOnMeson ? mesonJumpForce : jumpForce;
            rb.AddForce(Vector3.up * appliedJumpForce, ForceMode.Impulse);
            isOnGround = false;
            isOnMeson = false;
            playerSounds.PlayJump();
        }
    }

    //Cheks if player is on ground to prevent it from double jumping. 
    private void OnCollisionEnter (Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isOnGround = true;
            isOnMeson = false;
        }
        else if (collision.gameObject.CompareTag("Meson"))
        {
            isOnGround = true;
            isOnMeson = true;
        }
    }

    //This will help us to call the PlayerSounds to play puddle's enter just once.
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Puddle"))
        {
            contactTimer = 0f;
            playerSounds.PlayPuddleEnter();
        }
    }

    //checks if player remains on puddles. 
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
            freshness = Mathf.Min(freshness + 25, 100); //prevents freshness from exceed 100.
            contactTimer = 0f;
            isOnPuddle = false;
            playerSounds.PlayPuddleHeal();
            Destroy(other.gameObject);
        }
    }

    //check if player left the puddle before 2 seconds. 
    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Puddle")) return;

        contactTimer = 0f;
        isOnPuddle = false;
    }

    //SHOOOOOOOOOOOOOOOOOOOOOOOOT

    void Shoot()
    {
        //if left click wasn't press, do not continue. 
        if (!Mouse.current.leftButton.wasPressedThisFrame) return;

        //if player is in cooldown, return.
        if(Time.time < nextShootTime) return;

        //prevents from shoot if player clicks on any UI object. 
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

        //If there is no prefab to throw, return. 
        if (cutleryPrefab == null) return;

        //creates a ray from camera to player's click. 
        Ray cameraRay = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());

        //Final point to throw prefab.
        Vector3 targetPoint = cameraRay.GetPoint(300f);
        float closestDist = float.MaxValue;

        // Ignore triggers, Ignore Raycast layer, player's own collider, and ceiling objects
        RaycastHit[] hits = Physics.RaycastAll(cameraRay, 300f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.transform.IsChildOf(transform)) continue;
            if (hit.collider.CompareTag("Techo")) continue;
            if (hit.distance < closestDist)
            {
                closestDist = hit.distance;
                targetPoint = hit.point;
            }
        }

        //stores the origin = player's position with 0.85f offset. 
        Vector3 origin = transform.position + Vector3.up * 0.85f;

        //Create a vector with magnitude 1 to maintain the direction.
        Vector3 direction = (targetPoint - origin).normalized;

        //Creates a ray to verify prefab path once it is shoot.
        Ray playerRay = new Ray(origin, direction);
        Debug.DrawRay(playerRay.origin, playerRay.direction * 100f, Color.red, 2f);

        // rotates player to teh shoot direction.
        Vector3 lookDirection = direction;
        lookDirection.y = 0f;
        if (lookDirection.sqrMagnitude > 0.001f)
        {
            transform.rotation = Quaternion.LookRotation(lookDirection);
        }

        //Player shoot sound:
        playerSounds.PlayThrow();

        //Creates vector which we will use to spawn prefab with the offset created at beginning.
        Vector3 spawnPos = origin + direction * spawnForwardOffset;
        spawnPos.y = Mathf.Max(spawnPos.y, transform.position.y + 0.1f);

        //shoots.
        GameObject spawned = Instantiate(cutleryPrefab, spawnPos, Quaternion.LookRotation(direction));
        if (playerCollider != null)
        {
            foreach (Collider projCol in spawned.GetComponentsInChildren<Collider>(true))
            {
                Physics.IgnoreCollision(projCol, playerCollider, true);
            }
        }

        CutleryPickup pickup = spawned.GetComponent<CutleryPickup>();
        if (pickup != null)
        {
            pickup.NotifyThrownBy(playerCollider, 0.45f);
        }

        //starts cooldown for next shoot.
        nextShootTime = Time.time + throwCooldown;

        // decreases cutlery inventory. 
        CutleryDecrease();
    }

    void CutleryDecrease ()
    {
        switch (selectedCutlery) 
        {
            case 0:
                forks--;
                if (forks <= 0) cutleryPrefab = null;
                break;

            case 1:
                knive--;
                if (knive <= 0) cutleryPrefab = null;
                break;

            case 2:
                spoons--;
                if (spoons <= 0) cutleryPrefab = null;
                break;
        }
    }

    //based on weaponIndex, choose cutlery prefab. 
    public void SelectWeapon(int weaponIndex)
    {
        selectedCutlery = weaponIndex;
        if (weaponIndex == 0) cutleryPrefab = forkPrefab;
        else if (weaponIndex == 1) cutleryPrefab = knivePrefab;
        else if (weaponIndex == 2) cutleryPrefab = spoonPrefab;
    }

    void Death()
    {
        if(freshness <= 0) playerSounds.PlayDeath();
    }
}