using System.Diagnostics;
using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public Rigidbody rb;
    public Animator anim;
    public Transform cam;              // leave empty, it finds the camera itself
    public float speed = 5f;
    public float jumpForce = 5f;
    public bool canJump = true;
    public bool isJumping = false;
    public float turnSpeed = 12f;      // how fast he turns to face the direction
    public float facingOffset = 0f;    // set to 180 if he faces the wrong way
    public float acceleration = 40f;
    public float deceleration = 25f;

    float yaw;
    Quaternion baseRot;
    [HideInInspector] public Vector2 joystickInput;

    Vector3 input;

    public void SetMove(Vector2 value)
    {
        joystickInput = value;

    }


    void Awake()
    {
        UnityEngine.Debug.Log("Game has started");
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        rb.linearDamping = 0f;
        rb.angularDamping = 0f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        if (anim) anim.applyRootMotion = false;
        if (!cam) cam = Camera.main.transform;

        baseRot = transform.rotation;   // remember how he is standing at the start
        yaw = 0f;
        Vector3 f = transform.forward; f.y = 0f;
        yaw = f.sqrMagnitude > 0.001f ? Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg : 0f;

    }

    void Update()
    {
        Movement();
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Jump();
            
        }
        
        
    }

    void FixedUpdate()
    {
       Rotation_Slide();
    }

    void Movement()
    {
        float x = 0f, z = 0f;

        // Keyboard, for testing in the Editor
        if (Input.GetKey(KeyCode.W)) z += 1f;
        if (Input.GetKey(KeyCode.S)) z -= 1f;
        if (Input.GetKey(KeyCode.D)) x += 1f;
        if (Input.GetKey(KeyCode.A)) x -= 1f;

        // Joystick
        x += joystickInput.x;
        z += joystickInput.y;

        input = new Vector3(x, 0f, z);
        if (input.sqrMagnitude > 1f) input.Normalize();

        anim.SetBool("iswalking", true);
        anim.SetFloat("walkingvalue", input.sqrMagnitude);

        // If the player is not moving, set the walking animation to false
        AnimatorStateInfo stateInfo = anim.GetCurrentAnimatorStateInfo(0);
        if (stateInfo.IsName("playerWalk"))
        {
            if (input.sqrMagnitude < 0.01f)
            {
                anim.SetBool("iswalking", false);
            }
        }
        
    }

    void Rotation_Slide()
    {
         // Which way is "forward" and "right" on screen, flattened onto the ground
        Vector3 fwd = cam.forward;  fwd.y = 0f;  fwd.Normalize();
        Vector3 right = cam.right;  right.y = 0f; right.Normalize();

        Vector3 dir = fwd * input.z + right * input.x;

        // Turn to face the direction he is moving
        if (dir.sqrMagnitude > 0.01f)
            {
                float targetYaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg + facingOffset;
                yaw = Mathf.MoveTowardsAngle(yaw, targetYaw, turnSpeed * 60f * Time.fixedDeltaTime);
            }

            // the starting pose (including any tilt) stays, only the turn is added
            transform.rotation = Quaternion.Euler(0f, yaw, 0f) * baseRot;

        // Movement with the small slide
        Vector3 target = dir * speed;
        Vector3 current = rb.linearVelocity;
        Vector3 flat = new Vector3(current.x, 0f, current.z);

        float rate = input.sqrMagnitude > 0.01f ? acceleration : deceleration;
        flat = Vector3.MoveTowards(flat, target, rate * Time.fixedDeltaTime);

        rb.linearVelocity = new Vector3(flat.x, current.y, flat.z);
    }

        void OnTriggerEnter(Collider collision)
    { 
        UnityEngine.Debug.Log("Touched: " + collision.gameObject.name );
        if (collision.gameObject.CompareTag("Ground"))
        {
            isJumping = false;
            canJump = true;
            anim.SetBool("canJump", false);
        }
    }

    void Jump()
    {
        // Jumping code would go here
         UnityEngine.Debug.Log("Should be jumping");
        if(isJumping == false && canJump)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isJumping = true;
            canJump = false;
            anim.SetBool("canJump", true);

            anim.SetBool("iswalking", false);
        }
    
    }

    public void OnJumpPressed(bool pressed)
    {
        if (pressed)
        {
            UnityEngine.Debug.Log("Jump button is pressed");
            Jump();
        }
    }

}