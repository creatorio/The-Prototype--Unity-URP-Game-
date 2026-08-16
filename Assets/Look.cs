using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;


public class MouseLook : MonoBehaviour
{
    [Header("Animation")]
    [Header("Animator")]
    public Animator animator;

    [Header("IK – Hands")]
    public Transform rightHandTarget;
    public Transform leftHandTarget;

    [Range(0f, 1f)]
    public float handIKWeight = 1f;

    #region === CAMERA ===
    [Header("Camera")]
    [Tooltip("Mouse sensitivity for looking around")]
    public float mouseSensitivity = 17.5f;
    #endregion


    #region === GROUND & SLOPES ===
    [Header("Ground Check")]
    [Tooltip("Distance to raycast down to check if grounded")]
    public float groundCheckDistance = 1.8f;

    [Tooltip("Layers considered ground")]
    public LayerMask groundMask;

    [Space(5)]

    [Tooltip("Maximum slope angle before forced sliding")]
    public float maxSlope = 70f;
    #endregion


    #region === MOVEMENT ===
    [Header("Movement")]
    [Tooltip("Base movement force")]
    public float force = 1f;

    [Tooltip("Multiplier applied when sprinting")]
    public float sprintFactor = 1.5f;

    [Tooltip("Upward velocity added when jumping")]
    public float jumpHeight = 7f;

    [Space(5)]
    [Tooltip("Time taken to reach full acceleration")]
    public float accelerationTime = 0.4f;

    [Tooltip("Acceleration curve controlling movement ramp-up")]
    public AnimationCurve accelerationCurve;
    #endregion


    #region === SLIDE ===
    [Header("Slide")]
    [Tooltip("Duration of slide state in seconds")]
    public float slideDuration = 0.6f;

    [Tooltip("Force applied while sliding")]
    public float slideForce = 10f;
    [Tooltip("Time to wait to slide again")]
    public float slideCooldown = 0.8f;
    #endregion


    #region === WALL JUMP ===
    [Header("Wall Jump")]
    [Tooltip("Horizontal force applied when wall jumping")]
    public float wallJumpForce = 7f;

    [Tooltip("Vertical force applied when wall jumping")]
    public float wallJumpUpForce = 6f;

    [Tooltip("Distance to check for wall jump surface")]
    public float wallCheckDistance = 1f;

    [Tooltip("Layers allowed for wall jumping")]
    public LayerMask wallJumpMask;
    #endregion


    #region === LADDER ===
    [Header("Ladder")]
    [Tooltip("Layers considered ladders")]
    public LayerMask ladderMask;

    [Tooltip("Climbing speed on ladders")]
    public float climbSpeed = 4f;
    #endregion


    #region === SWIMMING ===
    [Header("Swimming")]
    [Tooltip("Movement speed while swimming")]
    public float swimSpeed = 4f;
    public LayerMask swimLayer;

    [Tooltip("Upward buoyancy force while swimming")]
    public float buoyancy = 3f;
    #endregion


    #region === HANG & LEDGE ===
    [Header("Hang / Ledge")]
    [Tooltip("Forward distance to check for a ledge")]
    public float ledgeForwardCheck = 0.6f;

    [Tooltip("Height above ledge to check for free space")]
    public float ledgeHeight = 1.5f;

    [Tooltip("Distance offset from wall while hanging")]
    public float hangOffset = 0.4f;

    [Tooltip("Layers considered hangable ledges")]
    public LayerMask ledgeMask;

    [Space(5)]
    [Tooltip("Time taken to smoothly enter hang state")]
    public float hangEnterDuration = 0.15f;

    [Tooltip("Idle sway amount while hanging")]
    public float hangSwayAmount = 0.0565f;

    [Tooltip("Cooldown after leaving hang before rehanging")]
    public float hangCooldown = 0.35f;
    #endregion


    #region === SHIMMY ===
    [Header("Shimmy")]
    [Tooltip("Speed of sideways movement while hanging")]
    public float shimmySpeed = 0.01f;

    [Tooltip("Distance to check sideways for shimmy support")]
    public float shimmyCheckDistance = 0.4f;

    [Tooltip("Vertical offset for shimmy raycasts")]
    public float shimmyRayHeight = 1.4f;
    #endregion


    #region === MANTLE ===
    [Header("Mantle")]
    [Tooltip("Forward distance to check if mantling is possible")]
    public float mantleCheckDistance = 0.6f;

    [Tooltip("Vertical height climbed during mantle")]
    public float mantleHeight = 1.5f;

    [Tooltip("Duration of the mantle animation")]
    public float mantleDuration = 0.25f;

    [Tooltip("Layers allowed for mantling")]
    public LayerMask mantleMask;
    #endregion


    #region === CAMERA EFFECTS ===
    [Header("Camera Effects")]
    [Tooltip("Speed of head bob animation")]
    public float bobSpeed = 10f;

    [Tooltip("Vertical amount of head bob")]
    public float bobAmount = 0.15f;

    [Space(5)]
    [Tooltip("Camera FOV while walking")]
    public float walkFOV = 60f;

    [Tooltip("Camera FOV while sprinting")]
    public float runFOV = 72f;

    [Tooltip("Speed of FOV transition")]
    public float fovSpeed = 8f;
    [Tooltip("Camera local Y position when standing")]
    public float standCameraHeight = 0.9f;

    [Tooltip("Camera local Y position when crouching")]
    public float crouchCameraHeight = 0.55f;

    [Tooltip("Speed of camera height transition")]
    public float crouchCameraSpeed = 8f;
    [Tooltip("Max downward camera dip on landing")]
    public float landingDipAmount = 0.18f;

    [Tooltip("How fast the dip happens")]
    public float landingDipSpeed = 14f;

    [Tooltip("How fast camera recovers")]
    public float landingRecoverSpeed = 10f;

    [Tooltip("Minimum fall velocity to trigger dip")]
    public float minLandVelocity = -0.5f;

    float landingDipCurrent;
    float landingDipTarget;
    bool wasGrounded;
    #endregion


    #region === STATE & CORE ===
    [Header("State")]
    [Tooltip("Player rigidbody reference")]
    public Rigidbody rb;

    [Tooltip("Current player state")]
    public enum State
    {
        Idle, Walk, Run, Crouch, Slide, Jump, Air, Ladder, Swim, Hang, Mantle
    }
    public State state;
    public enum CamState
    {
        //fullcamcontrolnorotateplayer
        FullControl = 180,
        //camoffset 1
        CamRot45 = 45,
        //camoffset 0
        NoCamRot = 0
    }
    public CamState camState;
    [Space(5)]
    [Tooltip("Timer used for smooth corner turning while hanging")]
    public float cornerTurnTimer;
    #endregion

    #region === SLIDE CAMERA TILT ===
    [Header("Slide Camera")]
    [Tooltip("Camera tilt angle during slide")]
    public float slideTilt = 10f;

    [Tooltip("Tilt smooth speed")]
    public float slideTiltSpeed = 8f;
    #endregion
    public void OnParentTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == swimLayer) swimming = true;
    }

    public void OnParentTriggerExit(Collider other)
    {
        if (other.gameObject.layer == swimLayer) swimming = false;
    }

    float hangCooldownTimer;
    float slideCooldownTimer;
    bool enteringHang;
    float hangTimer;

    bool crouchPressed;
    Vector3 hangStartPos;
    Vector3 hangTargetPos;
    bool isHanging;
    Vector3 hangPosition;
    float smoothMouseX;
    float smoothMouseY;
    bool isMantling;
    Vector3 mantleStart;
    Vector3 mantleEnd;
    float mantleTimer;
    private float bobTimer;
    private Vector3 camStartPos;
    private float xRotation = 0f;
    private float yRotation = 0f;
    private Vector3 groundNormal = Vector3.up;
    bool grounded, sprinting, crouching, jumping, onLadder, swimming;
    float accelTimer, slideTimer;
    private Vector3 input = Vector3.zero;
    void HandleHangInput()
    {
        if (!isHanging) return;
        if (!Physics.Raycast(transform.position + Vector3.up * 0.5f, -normal, 0.5f))
        {
            StartMantle();
        }
    }
    bool CanHang(out Vector3 hangPos)
    {
        hangPos = Vector3.zero;

        Vector3 origin = transform.position + Vector3.up * 1.4f;
        if (!Physics.Raycast(origin, transform.parent.forward,
            out RaycastHit wallHit, ledgeForwardCheck, ledgeMask))
            return false;

        Vector3 topOrigin = wallHit.point + Vector3.up * ledgeHeight;
        if (!Physics.Raycast(topOrigin, Vector3.down,
            out RaycastHit topHit, ledgeHeight, ledgeMask))
            return false;

        hangPos = topHit.point - -wallHit.normal * hangOffset;

        return true;
    }
    void StartMantle()
    {
        animator.SetBool("Hanging", false);
        isHanging = false;
        isMantling = true;

        state = State.Mantle;
        animator.SetTrigger("Mantle");

        mantleStart = transform.position;
        mantleEnd = transform.position + Vector3.up * 1.2f + transform.forward * 1f;

        mantleTimer = 0f;
    }
    void TryHang()
    {
        if (grounded || isHanging || isMantling || enteringHang) return;

        if (CanHang(out Vector3 pos))
        {
            enteringHang = true;
            hangTimer = 0f;
            state = State.Hang;

            rb.isKinematic = true;
            rb.linearVelocity = Vector3.zero;

            hangStartPos = transform.position;
            hangTargetPos = pos;

            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            animator.SetBool("Hanging", true);
        }
    }
    void HandleHangEnter()
    {
        if (!enteringHang) return;

        hangTimer += Time.fixedDeltaTime;
        float t = hangTimer / hangEnterDuration;

        // Smooth ease-in
        t = Mathf.SmoothStep(0f, 1f, t);

        transform.parent.parent.position = Vector3.Lerp(hangStartPos, hangTargetPos, t);

        if (t >= 1f)
        {
            enteringHang = false;
            isHanging = true;
            animator.SetBool("Hanging", true);
        }
    }
    void HandleMantle()
    {
        if (!isMantling) return;
        state = State.Mantle;
        mantleTimer += Time.fixedDeltaTime;
        float t = mantleTimer / mantleDuration;
        isHanging = false;
        transform.parent.parent.position = Vector3.Lerp(mantleStart, mantleEnd, t);
        if (t >= 1f)
        {
            isMantling = false;
            rb.isKinematic = false;
            state = State.Idle;
        }
    }
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        camStartPos = Camera.main.transform.localPosition;
        standCameraHeight = camStartPos.y;
        rb.linearDamping = 1f;
    }
    public float smoothSpeed = 10f;
    void Update()
    {
        var mouse = Mouse.current;

        float mouseX = mouse.delta.ReadValue().x * mouseSensitivity * Time.deltaTime;
        float mouseY = mouse.delta.ReadValue().y * mouseSensitivity * Time.deltaTime;

        smoothMouseY = Mathf.Lerp(smoothMouseY, mouseY, smoothSpeed * Time.deltaTime);
        xRotation -= smoothMouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        //7
        yRotation += mouseX;
        float parentY = transform.parent.parent.rotation.eulerAngles.y;

        // Get shortest angle difference (-180 to 180)
        float delta = Mathf.DeltaAngle(parentY, yRotation);

        if (delta > (float)camState)
        {
            transform.parent.parent.rotation = Quaternion.Lerp(transform.parent.parent.rotation, Quaternion.Euler(0f, yRotation - (float)camState, 0f), Time.deltaTime * 15f);
        }
        else if (delta < -(float)camState)
        {
            transform.parent.parent.rotation = Quaternion.Lerp(transform.parent.parent.rotation, Quaternion.Euler(0f, yRotation + (float)camState, 0f), Time.deltaTime * 15f);
        }
        transform.parent.rotation = Quaternion.Euler(transform.parent.rotation.eulerAngles.x, yRotation, transform.parent.rotation.eulerAngles.z);
        //92615200010230 -- Complaint Number
    }
    void HandleHangIdle()
    {
        float sway = Mathf.Sin(Time.time * 4f) * hangSwayAmount;
        transform.parent.parent.position = hangTargetPos + Vector3.up * sway;
    }
    void DropFromLedge()
    {
        isHanging = false;
        rb.isKinematic = false;
        state = State.Air;
        hangCooldownTimer = hangCooldown;
    }
    int CanShimmy(float direction, out RaycastHit hithit)
    {
        // ---------- SETTINGS ----------
        float wallRayHeight = -1.2f;     // chest / hands
        float bodyRayHeight = -0.65f;    // capsule center

        float wallRayDist = 0.9f;
        float topRayDist = 1.8f;
        float bodyRayDist = 0.51f;

        hithit = default;
        // ------------------------------

        // 🔵 INITIAL WALL CHECK (existing wall)
        Vector3 wallCheckOrigin = transform.position - Vector3.up * 1f;

        Debug.DrawRay(
            wallCheckOrigin,
            transform.forward * wallRayDist,
            Color.cyan
        );

        bool hit = Physics.Raycast(
            wallCheckOrigin,
            transform.forward,
            out RaycastHit wallCheckHit,
            wallRayDist,
            ledgeMask
        );

        if (!hit)
            return 0;

        normal = wallCheckHit.normal;

        // 🧱 Compute shimmy direction ALONG wall
        Vector3 shimmyDir = Vector3.Cross(Vector3.up, normal).normalized * direction;

        // 🔴 RAY 1 — WALL CONTINUATION (sideways)
        Vector3 wallOrigin = transform.position + Vector3.up * wallRayHeight;
        Vector3 wallDir = (shimmyDir - normal).normalized;

        Debug.DrawRay(
            wallOrigin,
            wallDir * wallRayDist,
            Color.red
        );

        bool wallHit = Physics.Raycast(
            wallOrigin,
            wallDir,
            out RaycastHit Wallhit,
            wallRayDist,
            ledgeMask
        );

        if (!wallHit)
            return 0;

        // 🟡 CORNER CHECK (normal change)
        float angleDiff = Vector3.Angle(normal, Wallhit.normal);
        if (Math.Abs(angleDiff) > 5f)
        {
            Debug.DrawRay(
                Wallhit.point,
                Wallhit.normal,
                Color.yellow
            );
            return 2; // corner detected
        }

        normal = Wallhit.normal;

        // 🟢 RAY 2 — LEDGE TOP SUPPORT
        Vector3 topOrigin = transform.position - normal * 0.505f;

        Debug.DrawRay(
            topOrigin,
            Vector3.down * topRayDist,
            Color.green
        );

        bool topHit = Physics.Raycast(
            topOrigin,
            Vector3.down,
            out hithit,
            topRayDist,
            ledgeMask
        );

        if (!topHit)
            return 0;

        // 🔵 RAY 3 — BODY SUPPORT (still near wall)
        Vector3 bodyOrigin = transform.position + Vector3.up * bodyRayHeight;

        Debug.DrawRay(
            bodyOrigin,
            -normal * bodyRayDist,
            Color.blue
        );

        bool bodyHit = Physics.Raycast(
            bodyOrigin,
            -normal,
            bodyRayDist,
            ledgeMask
        );

        if (!bodyHit)
            return 0;

        // ✅ All conditions satisfied
        return 1;
    }
    bool TryCornerTurn(float dir, out RaycastHit wallHit)
    {
        wallHit = default;

        // Direction along the ledge
        Vector3 tangent = Vector3.Cross(Vector3.up, normal).normalized * dir;
        Vector3 origin = transform.position - Vector3.up * 1f - normal * 0.505f + tangent * 1f;
        return Physics.Raycast(origin, -tangent, out wallHit, 1f, ledgeMask);

    }
    bool turningCorner;

    Vector3 cornerStartPos;
    Vector3 cornerTargetPos;
    void ApplyCornerTurn(RaycastHit hit)
    {
        if (turningCorner) return;

        normal = hit.normal;

        cornerStartPos = transform.parent.parent.position;
        cornerTurnTimer = 0f;
        turningCorner = true;
        cornerRootMotion = true;

        animator.applyRootMotion = true;
        animator.SetTrigger("CornerTurn");
    }
    bool cornerRootMotion;
    Vector3 normal;
    void HandleCornerTurn()
    {
        if (!turningCorner) return;

        cornerTurnTimer += Time.fixedDeltaTime;

        if (cornerTurnTimer >= 0.15f) // match animation length
        {
            animator.applyRootMotion = false;
            cornerRootMotion = false;

            hangTargetPos = transform.parent.parent.position;
            turningCorner = false;
        }
    }
    void HandleShimmy()
    {
        float h = 0f;

        if (Keyboard.current.aKey.isPressed) h = -1f;
        if (Keyboard.current.dKey.isPressed) h = 1f;

        if (Mathf.Abs(h) < 0.01f) return;
        int canShimmy = CanShimmy(-h, out RaycastHit Hit);
        if (canShimmy == 0)
        {
            if (TryCornerTurn(-h, out RaycastHit cornerHit))
            {
                ApplyCornerTurn(cornerHit);
                return;
            }
            return;
        }
        else if (canShimmy == 2)
            return;// STOP at corner
        Vector3 shimmyDir = Vector3.Cross(Vector3.up, normal).normalized;
        Vector3 move = shimmyDir * -h * shimmySpeed * Time.fixedDeltaTime;
        hangTargetPos = Hit.point + normal * hangOffset + normal * 0.005f + move;
    }

    void WallJumpFromHang()
    {
        isHanging = false;
        rb.isKinematic = false;
        state = State.Air;

        Vector3 jumpDir = (-transform.parent.forward * wallJumpForce)
                          + (Vector3.up * wallJumpUpForce);

        rb.linearVelocity = Vector3.zero;
        rb.AddForce(jumpDir, ForceMode.VelocityChange);

        hangCooldownTimer = hangCooldown;
    }
    bool jumped;
    float currentTilt = 0;
    void HandleSlideCameraTilt()
    {
        float targetTilt = (state == State.Slide)
        ? slideTilt
        : 0f;

        currentTilt = Mathf.Lerp(
            currentTilt,
            targetTilt,
            Time.deltaTime * slideTiltSpeed
        );

        transform.rotation = Quaternion.Euler(transform.rotation.eulerAngles.x, transform.rotation.eulerAngles.y, currentTilt);
        float tmpx = xRotation;
        if (tmpx < -45)
        {
            tmpx = -45;
            transform.rotation = Quaternion.Euler(xRotation, transform.parent.rotation.eulerAngles.y, transform.parent.rotation.eulerAngles.z);
        }
        transform.parent.rotation = Quaternion.Euler(tmpx, transform.parent.rotation.eulerAngles.y, transform.parent.rotation.eulerAngles.z);
    }
    void FixedUpdate()
    {
        Vector3 horizontalVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        float currentSpeed = horizontalVel.magnitude;
        //Debug.Log(currentSpeed);
        CheckGround();
        HandleLandingDip(grounded);
        CheckLadder();
        UpdateState();
        if (hangCooldownTimer > 0)
        {
            hangCooldownTimer -= Time.fixedDeltaTime;
        }
        if (slideCooldownTimer > 0)
        {
            slideCooldownTimer -= Time.fixedDeltaTime;
        }
        if (state == State.Slide && jumping)
        {
            state = State.Air;
            slideTimer = 0f;
            slideCooldownTimer = 0f;
            animator.SetTrigger("SlideEnd");
            jump();
            return;
        }
        if (isMantling)
        {
            HandleMantle();
            return;
        }

        if (enteringHang)
        {
            HandleHangEnter();
            return;
        }

        if (isHanging)
        {
            state = State.Hang;
            HandleHangIdle();
            HandleCornerTurn();
            HandleShimmy();

            if (Keyboard.current.sKey.isPressed)
            {
                DropFromLedge();
                animator.SetBool("Hanging", false);
            }
            if (Keyboard.current.spaceKey.isPressed && Keyboard.current.wKey.isPressed)
            {
                WallJumpFromHang();
                animator.SetBool("Hanging", false);
            }
            if (Keyboard.current.spaceKey.isPressed)
                HandleHangInput();

            return;
        }
        if (!grounded && hangCooldownTimer <= 0f)
        {
            TryHang();
        }
        rb.AddForce(Physics.gravity * 1f, ForceMode.Acceleration);
        input = Vector3.zero;
        sprinting = false;
        jumping = false;
        float slopeAngle = Vector3.Angle(groundNormal, Vector3.up);
        float speed = force;
        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed) input.z = 1f;
            if (Keyboard.current.sKey.isPressed) input.z = -1f;
            if (Keyboard.current.aKey.isPressed) input.x = -1f;
            if (Keyboard.current.dKey.isPressed) input.x = 1f;
            bool crouchKey = Keyboard.current.shiftKey.isPressed;
            crouchPressed = crouchKey && !crouching;
            crouching = crouchKey;
            if (Keyboard.current.ctrlKey.isPressed && input.z == 1) { if (!crouching) { speed *= sprintFactor; } sprinting = true; }
            if (Keyboard.current.spaceKey.isPressed) jumping = true;
            if (!Keyboard.current.spaceKey.isPressed) jumped = false;
        }

        input = Vector3.ClampMagnitude(input, 1f);

        bool moving = input.magnitude > 0.1f;

        if (moving)
            accelTimer += Time.fixedDeltaTime;
        else
            accelTimer -= Time.fixedDeltaTime;

        accelTimer = Mathf.Clamp(accelTimer, 0f, accelerationTime);

        float t = accelTimer / accelerationTime;
        float accelMultiplier = accelerationCurve.Evaluate(t);

        float targetSpeed = speed * accelMultiplier;
        if (jumping && grounded && !jumped)
        {

            animator.SetTrigger("Jump");
            jump();
            jumped = true;
        }
        switch (state)
        {
            case State.Slide:
                SlideMove();
                return;

            case State.Ladder:
                LadderMove();
                return;

            case State.Swim:
                SwimMove();
                return;
            case State.Air:
                WallJump();
                break;
        }
        if (grounded)
        {
            if (slopeAngle > 75f)
            {
                // treat as wall
                return;
            }
            else if (slopeAngle <= maxSlope)
            {
                Vector3 moveDir = transform.parent.parent.TransformDirection(input);
                moveDir = Vector3.ProjectOnPlane(moveDir, groundNormal).normalized;
                if (state == State.Crouch) targetSpeed *= 0.6f;
                rb.linearVelocity = moveDir * targetSpeed + new Vector3(0f, rb.linearVelocity.y, 0f);
            }
            else
            {
                Vector3 slideDir = Vector3.ProjectOnPlane(Vector3.down, groundNormal);
                rb.AddForce(slideDir * slideForce, ForceMode.Acceleration);
            }
        }
        if (state == State.Air)
        {
            Vector3 moveDir = transform.parent.parent.TransformDirection(input);
            moveDir = Vector3.ProjectOnPlane(moveDir, groundNormal).normalized;
            if (state == State.Crouch) targetSpeed *= 0.6f;
            rb.AddForce(moveDir * targetSpeed * 0.35f, ForceMode.Acceleration);
        }
        if (!grounded && !onLadder && !swimming)
            rb.AddForce(Physics.gravity * 1, ForceMode.Acceleration);
    }
    void jump()
    {
        float bonus = (state == State.Slide) ? sprintFactor * 1.1f : (sprinting ? sprintFactor : 1f);
        Vector3 bonusNormal = transform.forward * bonus;
        rb.linearVelocity = new Vector3(
            rb.linearVelocity.x * bonusNormal.x,
            jumpHeight,
            rb.linearVelocity.z * bonusNormal.z
        );
    }
    void LadderMove()
    {
        state = State.Ladder;
        rb.linearVelocity = new Vector3(0, input.z * climbSpeed, 0);
        if (jumping)
        {
            rb.linearVelocity = new Vector3(0, 1 * climbSpeed, 0);
        }
    }
    void SlideMove()
    {
        Vector3 downhillDir = Vector3.ProjectOnPlane(Vector3.down, groundNormal).normalized;

        float slopeAngle = Vector3.Angle(groundNormal, Vector3.up);
        float slopeFactor = Mathf.InverseLerp(0f, maxSlope, slopeAngle);

        Vector3 slideDir = (downhillDir + transform.parent.parent.forward).normalized;
        Debug.Log(slideDir * slideForce * (slopeFactor + 1f));
        rb.AddForce(slideDir * slideForce * (slopeFactor + 1f), ForceMode.Impulse);
        slideCooldownTimer = slideCooldown;
    }
    void WallJump()
    {
        if (!jumping) return;

        if (Physics.Raycast(transform.position, transform.parent.forward, out RaycastHit hit, wallCheckDistance, wallJumpMask))
        {
            Vector3 dir = hit.normal + Vector3.up + transform.parent.forward;
            if (Math.Abs(Vector3.Angle(hit.normal, transform.parent.forward)) < 20) { return; }
            rb.linearVelocity = Vector3.zero;
            rb.AddForce(dir.normalized * wallJumpForce, ForceMode.Impulse);
            jumping = false;
        }
    }
    void SwimMove()
    {
        if (state != State.Swim) return;
        input.y = 0;
        if (Keyboard.current.spaceKey.isPressed) input.y = 1;
        if (Keyboard.current.shiftKey.isPressed) input.y = -1;
        Vector3 swimDir = transform.TransformDirection(input);
        rb.linearVelocity = swimDir * swimSpeed;

        rb.AddForce(Vector3.up * (buoyancy * 2f * 1.1f), ForceMode.Acceleration);
    }
    void HandleLandingDip(bool grounded)
    {
        if (!wasGrounded && grounded && rb.linearVelocity.y < minLandVelocity)
        {
            animator.SetTrigger("Land");
            float impact = Mathf.InverseLerp(
                minLandVelocity,
                minLandVelocity * 2f,
                rb.linearVelocity.y
            );

            landingDipTarget = Mathf.Lerp(
                landingDipAmount * 0.4f,
                landingDipAmount,
                impact
            );
        }

        wasGrounded = grounded;
    }
    void LateUpdate()
    {
        FOVKick();
        HeadBob();
        HandleCrouchCamera();
        HandleSlideCameraTilt();
        UpdateAnimator();
    }

    void UpdateAnimator()
    {
        animator.SetBool("isGrounded", grounded);
        animator.SetBool("isMoving", input.magnitude > 0.1f);
        animator.SetBool("isWalking", state == State.Walk);
        animator.SetBool("isRunning", state == State.Run);
        animator.SetBool("isCrouching", state == State.Crouch);
        animator.SetBool("isSliding", state == State.Slide);
        animator.SetBool("isHanging", state == State.Hang);
        animator.SetBool("isClimbing", state == State.Ladder);
        animator.SetBool("isSwimming", state == State.Swim);
        animator.SetBool("isMantling", state == State.Mantle);
        animator.SetBool("isIdle", state == State.Idle);

        animator.SetFloat("moveX", input.x);
        animator.SetFloat("moveZ", input.z);
    }
    void UpdateState()
    {
        if (state == State.Hang || state == State.Mantle)
        {
            //fullcamcontrolnorotateplayer
            camState = CamState.FullControl;
            return;
        }

        if (swimming)
        {
            //camoffset 1
            camState = CamState.NoCamRot;
            state = State.Swim;
            return;
        }

        if (onLadder)
        {
            //fullcamcontrolnorotateplayer
            camState = CamState.FullControl;
            state = State.Ladder;
            return;
        }

        if (!grounded)
        {
            //camoffset 1
            camState = CamState.CamRot45;
            state = State.Air;
            return;
        }

        if (jumping)
        {
            //camoffset 1
            camState = CamState.CamRot45;
            state = State.Jump;
            return;
        }

        if (state == State.Slide)
        {
            //fullcamcontrolnorotateplayer
            camState = CamState.FullControl;
            slideTimer -= Time.fixedDeltaTime;
            if (slideTimer <= 0)
            {
                state = State.Crouch;
                animator.SetTrigger("SlideEnd");
            }
            return;
        }

        if (grounded && sprinting && crouchPressed && state != State.Slide)
        {
            //fullcamcontrolnorotateplayer
            if (slideCooldownTimer > 0f)
            {
                //camoffset 1
                state = State.Crouch;
                return;
            }
            state = State.Slide;
            slideTimer = slideDuration;
            animator.SetTrigger("SlideStart");
            return;
        }

        if (crouching)
        {
            //camoffset 1
            camState = CamState.CamRot45;
            state = State.Crouch;
            return;
        }

        if (input.magnitude < 0.1f)
        { //camoffset 1
            camState = CamState.CamRot45;
            state = State.Idle;
        }
        else if (sprinting)
        {
            //camoffset 0
            camState = CamState.NoCamRot;
            state = State.Run;
        }
        else
        {
            //camoffset 0
            camState = CamState.NoCamRot;
            state = State.Walk;
        }
    }
    float GetLandingDip()
    {
        landingDipCurrent = Mathf.Lerp(
            landingDipCurrent,
            landingDipTarget,
            Time.deltaTime * landingDipSpeed
        );

        landingDipTarget = Mathf.Lerp(
            landingDipTarget,
            0f,
            Time.deltaTime * landingRecoverSpeed
        );

        return -landingDipCurrent;
    }
    void HeadBob()
    {
        if (state == State.Walk || state == State.Run)
        {
            bobTimer += Time.deltaTime * bobSpeed;
            float bob = Mathf.Sin(bobTimer) * bobAmount * 0.5f;
            Camera.main.transform.localPosition = camStartPos + Vector3.up * bob;
        }
        else if (!(state == State.Slide))
        {
            bobTimer = 0;
            Camera.main.transform.localPosition =
                Vector3.Lerp(Camera.main.transform.localPosition, camStartPos, Time.deltaTime * 5f) + Vector3.up * GetLandingDip();
        }
    }
    void HandleCrouchCamera()
    {
        if (state == State.Hang || state == State.Mantle)
            return; // hanging uses its own positioning

        float targetY =
            (state == State.Crouch || state == State.Slide)
            ? crouchCameraHeight
            : standCameraHeight;

        Vector3 camPos = Camera.main.transform.localPosition;
        camPos.y = Mathf.Lerp(camPos.y, targetY, Time.deltaTime * crouchCameraSpeed);

        Camera.main.transform.localPosition = camPos;
    }
    void CheckGround()
    {
        if (Physics.Raycast(transform.position, Vector3.down,
            out RaycastHit hit, groundCheckDistance, groundMask))
        {

            grounded = true;
            groundNormal = hit.normal;
        }
        else
        {
            grounded = false;

            groundNormal = Vector3.up;
        }
    }

    void FOVKick()
    {
        float targetFOV = (state == State.Run || sprinting) ? runFOV : walkFOV;
        targetFOV = (state == State.Slide) ? runFOV + 2.5f : targetFOV;

        Camera.main.fieldOfView = Mathf.Lerp(
            Camera.main.fieldOfView,
            targetFOV,
            Time.deltaTime * fovSpeed
        );
    }
    void CheckLadder()
    {
        onLadder = Physics.Raycast(transform.position, transform.parent.forward, 1f, ladderMask);
    }
}
