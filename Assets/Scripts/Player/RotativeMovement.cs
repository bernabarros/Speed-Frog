using UnityEngine;

public class RotativeMovement : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rigidbody2D;
    [SerializeField] private Transform _groundCheck;
    [SerializeField] private LayerMask _groundLayer;

    [SerializeField] private float _movementSpeed = 7f;
    [SerializeField] private float _accelerationRate = 20f;
    [SerializeField] private float _jumpForce = 7f; // (lol)

    [SerializeField] private float _gravityStrength = 9.81f;
    [SerializeField] private float _groundCheckDistance = 0.2f;
    [SerializeField, Min(0f)] private float _maximumGroundCheckDistance = 1f;
    [SerializeField] private float _groundProbeOffset = 0.3f;
    [SerializeField] private float _groundSnapForce = 3f;
    [SerializeField] private float _rotationSpeed = 360f;
    [SerializeField] private float _returnToNormalSpeed = 90f;
    [SerializeField] private float _returnToNormalDelay = 0.25f;
    [SerializeField] private float _deaccelerationRate = 60f;
    [SerializeField] private float _frictionRate = 40f;
    [SerializeField] private float _slopeFactor = 80f;
    [SerializeField, Range(0f, 90f)] private float _minimumSlopeAngle = 30f;
    [SerializeField, Min(0f)] private float _airDragRate = 1.5f;
    [SerializeField, Min(0f)] private float _wallFallSpeedThreshold = 3f;
    [SerializeField] private AudioSource _jumpSfx;
    [SerializeField] private AudioSource _landSfx;

    private PlayerInputHandler input;
    private GrapplingHook grapplingHook;
    private SpriteRotationPlayer sprRot;
    private float horizontalInput;
    private Vector2 groundNormalOG;
    private Vector2 startingGravityDirection;
    private float startingRotation;
    private bool isJumping;
    private bool isGrounded;
    private bool waitingForGrappleLanding;
    private bool hasLeftGroundAfterGrapple;
    private float oneSideProbeDuration;

    public LayerMask GroundLayer => _groundLayer;
    public bool IsGrounded => isGrounded;
    public bool IsJumping => isJumping;

    private float Flatness => Vector2.Dot(groundNormalOG, -startingGravityDirection);

    private void Awake()
    {
        input = GetComponent<PlayerInputHandler>();
        grapplingHook = GetComponent<GrapplingHook>();
        sprRot = GetComponentInChildren<SpriteRotationPlayer>();
        groundNormalOG = transform.up; // direção de cima inicial
        startingGravityDirection = Physics2D.gravity.normalized; // o mesmo só que para gravidade
        startingRotation = _rigidbody2D.rotation;
    }

    private void Update()
    {
        horizontalInput = input.GetMovementInput().x;
        sprRot.FlipSprite(horizontalInput, isGrounded);
    }

    private void FixedUpdate()
    {
        if (grapplingHook.IsPulling || grapplingHook.IsAttached) // não move caso esteja agarrado ou a ser levado pela lingua
        {
            return;
        }

        HandleMovement();
    }

    private void HandleMovement()
    {
        bool touchingGround = TryGetGroundNormal(out Vector2 groundNormal, out bool noProbesHit);
        if (isJumping && touchingGround && Vector2.Dot(_rigidbody2D.linearVelocity, groundNormal) <= 0f)
        {
            isJumping = false;
        }

        bool gravityPullsAwayFromSurface = Vector2.Dot(startingGravityDirection, groundNormal) > 0f; // verifica se o player está a ser empurrado para fora da superfície
        // e assim calcula o produto escalar entre as gravidades

        bool isIdle = Mathf.Approximately(horizontalInput, 0f);
        isGrounded = touchingGround && !isJumping && !(isIdle && gravityPullsAwayFromSurface); // em superfícies onde a gravidade afasta o jogador, só mantém contacto enquanto há movimento

        if (waitingForGrappleLanding)
        {
            if (!isGrounded)
            {
                hasLeftGroundAfterGrapple = true;
            }
            else if (hasLeftGroundAfterGrapple)
            {
                _landSfx.spatialBlend = 0f;
                _landSfx.Play();
                waitingForGrappleLanding = false;
                hasLeftGroundAfterGrapple = false;
            }
        }

        if (isGrounded) groundNormalOG = groundNormal;

        Vector2 airHorizontalDirection = new Vector2(-startingGravityDirection.y, startingGravityDirection.x);

        if (isGrounded)
        {
            Vector2 tangent = GetSurfaceTangent(groundNormalOG);
            float slopeAngle = Mathf.Acos(Mathf.Clamp(Flatness, -1f, 1f)) * Mathf.Rad2Deg;
            float downhillAcceleration = slopeAngle >= _minimumSlopeAngle
                ? _slopeFactor * Vector2.Dot(startingGravityDirection, tangent)
                : 0f;
            float tangentSpeed = Vector2.Dot(_rigidbody2D.linearVelocity, tangent);

            if (isIdle && (Mathf.Approximately(downhillAcceleration, 0f) || tangentSpeed * downhillAcceleration < 0f))
                tangentSpeed = Mathf.MoveTowards(tangentSpeed, 0f, _frictionRate * Time.fixedDeltaTime);

            SetVelocityAlong(tangent, tangentSpeed + downhillAcceleration * Time.fixedDeltaTime);
        }

        if (horizontalInput != 0f)
        {
            Vector2 velocity = _rigidbody2D.linearVelocity;
            Vector2 tangent = isGrounded ? GetSurfaceTangent(groundNormalOG) : airHorizontalDirection;
            float currentSpeed = Vector2.Dot(velocity, tangent);
            float inputDirection = Mathf.Sign(horizontalInput);
            float acceleratedSpeed = currentSpeed;

            if (currentSpeed * inputDirection < 0f)
            {
                float deceleration = _deaccelerationRate;
                acceleratedSpeed = Mathf.MoveTowards(currentSpeed, inputDirection * _movementSpeed, deceleration * Time.fixedDeltaTime);
            }
            else if (currentSpeed * inputDirection < _movementSpeed)
            {
                acceleratedSpeed += inputDirection * _accelerationRate * Time.fixedDeltaTime;
                if (acceleratedSpeed * inputDirection > _movementSpeed)
                    acceleratedSpeed = inputDirection * _movementSpeed;
            }

            Vector2 normal = isGrounded ? groundNormalOG : -startingGravityDirection;
            Vector2 normalVelocity = normal * Vector2.Dot(velocity, normal);
            _rigidbody2D.linearVelocity = tangent * acceleratedSpeed + normalVelocity; // velocidade consoante a superficie
        }

        if (isGrounded && Flatness <= 0f)
        {
            Vector2 tangent = GetSurfaceTangent(groundNormalOG);
            float surfaceSpeed = Vector2.Dot(_rigidbody2D.linearVelocity, tangent);
            if (Mathf.Abs(surfaceSpeed) < _wallFallSpeedThreshold)
                isGrounded = false;
        }

        if (!isGrounded)
        {
            float horizontalSpeed = Vector2.Dot(_rigidbody2D.linearVelocity, airHorizontalDirection);
            SetVelocityAlong(airHorizontalDirection, horizontalSpeed * Mathf.Exp(-_airDragRate * Time.fixedDeltaTime));
        }

        if (noProbesHit)
        {
            oneSideProbeDuration += Time.fixedDeltaTime;
            if (oneSideProbeDuration >= _returnToNormalDelay)
                RotateToGround(false, _returnToNormalSpeed);
        }
        else
        {
            oneSideProbeDuration = 0f;
            RotateToGround(isGrounded, _rotationSpeed);
        }

        ApplyGravity(isGrounded, isIdle, gravityPullsAwayFromSurface);

        if (isGrounded)
        {
            if (Vector2.Dot(_rigidbody2D.linearVelocity, groundNormalOG) > 0f)
                SetVelocityAlong(groundNormalOG, 0f);

            _rigidbody2D.AddForce(-groundNormalOG * _groundSnapForce, ForceMode2D.Force);
        }
    }

    private void SetVelocityAlong(Vector2 direction, float speed)
    {
        _rigidbody2D.linearVelocity += direction * (speed - Vector2.Dot(_rigidbody2D.linearVelocity, direction));
    }

    private void RotateToGround(bool isGrounded, float rotationSpeed) // rotação cosoante a superficie
    {
        float targetAngle = isGrounded ? GetGroundAngle() : startingRotation;

        _rigidbody2D.MoveRotation(Mathf.MoveTowardsAngle(_rigidbody2D.rotation, targetAngle, rotationSpeed * Time.fixedDeltaTime));
    }

    private float GetGroundAngle() => Mathf.Atan2(groundNormalOG.y, groundNormalOG.x) * Mathf.Rad2Deg - 90f;


    public void AttachToSurface(Vector2 surfaceNormal)
    {
        groundNormalOG = surfaceNormal.normalized;
        isGrounded = true;
        isJumping = false;
        _rigidbody2D.rotation = GetGroundAngle();
    }

    public void NotifyGrappleLaunch()
    {
        waitingForGrappleLanding = true;
        hasLeftGroundAfterGrapple = false;
        isGrounded = false;
    }

    private void ApplyGravity(bool isGrounded, bool isIdle, bool gravityPullsAwayFromSurface)
    {
        if (isGrounded && gravityPullsAwayFromSurface && !isIdle)
            return;

        Vector2 gravity = startingGravityDirection * _gravityStrength;
        if (isGrounded)
            gravity = GetGroundGravity(groundNormalOG);

        _rigidbody2D.AddForce(gravity, ForceMode2D.Force);
    }

    private Vector2 GetSurfaceTangent(Vector2 groundNormal)
    {
        Vector2 tangent = new Vector2(groundNormal.y, -groundNormal.x);
        return Vector2.Dot(tangent, transform.right) < 0f ? -tangent : tangent;
    }

    private Vector2 GetGroundGravity(Vector2 groundNormal) // calcula quanto a gravidade é aplicada na velo consoante a superficie
    {
        Vector2 gravity = startingGravityDirection * _gravityStrength;
        return groundNormal * Vector2.Dot(gravity, groundNormal);
    }

    private bool TryGetGroundNormal(out Vector2 groundNormal, out bool noProbesHit) // tem 3 probes por baixo do jogador
    // um no centro e os outros dois nos lados; rodar lentamente apenas sem qualquer contacto
    {
        Vector2 gravityDirection = GetRotatedGravityDirection();
        Vector2 center = _groundCheck.position;
        Vector2 side = transform.right * _groundProbeOffset;
        bool centerGrounded = TryGetGroundHit(center, gravityDirection, out RaycastHit2D centerHit);
        bool leftGrounded = TryGetGroundHit(center - side, gravityDirection, out RaycastHit2D leftHit);
        bool rightGrounded = TryGetGroundHit(center + side, gravityDirection, out RaycastHit2D rightHit);
        noProbesHit = !centerGrounded && !leftGrounded && !rightGrounded;

        if (noProbesHit)
        {
            groundNormal = groundNormalOG;
            return false;
        }

        RaycastHit2D closestHit = default;
        float closestDistance = float.PositiveInfinity;
        if (centerGrounded)
        {
            closestHit = centerHit;
            closestDistance = centerHit.distance;
        }
        if (leftGrounded && leftHit.distance < closestDistance)
        {
            closestHit = leftHit;
            closestDistance = leftHit.distance;
        }
        if (rightGrounded && rightHit.distance < closestDistance)
            closestHit = rightHit;

        groundNormal = closestHit.normal;
        return true;
    }

    private bool TryGetGroundHit(Vector2 origin, Vector2 gravityDirection, out RaycastHit2D hit) // helper para trygetgroundnormal
    {
        hit = Physics2D.Raycast(origin, gravityDirection, GetGroundProbeDistance(), _groundLayer);
        return hit && Vector2.Dot(hit.normal, -gravityDirection) > 0f;
    }

    private float GetGroundProbeDistance()
    {
        float tangentSpeed = Mathf.Abs(Vector2.Dot(
            _rigidbody2D.linearVelocity,
            GetSurfaceTangent(groundNormalOG)));
        float maximumDistance = Mathf.Max(_groundCheckDistance, _maximumGroundCheckDistance);
        return Mathf.Min(_groundCheckDistance + tangentSpeed * Time.fixedDeltaTime, maximumDistance);
    }

    private Vector2 GetRotatedGravityDirection() // método para receber a direção da gravidade rodada, para que o player se mova consoante a superfície
        => Quaternion.Euler(0f, 0f, _rigidbody2D.rotation - startingRotation) * startingGravityDirection;

    public void Jump(Vector2 movementInput)
    /// ao saltar agarrado, uma superfície com a normal horizontal ou para baixo e input para baixo
    /// faz o jogador saltar para baixo. Nos restantes casos, salta para cima
    /// 
    /// input esquerda/direita também define a velocidade horizontal.
    {
        if (grapplingHook.IsPulling)
        {
            return;
        }

        if (grapplingHook.IsAttached)
        {
            Vector2 attachedNormal = groundNormalOG;
            Vector2 jumpDir;

            if (Vector2.Dot(attachedNormal, Vector2.up) < 0.001f &&
                movementInput.y < -0.1f)
            {
                jumpDir = Vector2.down;
            }
            else
            {
                jumpDir = Vector2.up;

                Vector2 velocity = _rigidbody2D.linearVelocity;
                velocity.x = _movementSpeed * movementInput.normalized.x;
                _rigidbody2D.linearVelocity = velocity;
            }

            grapplingHook.DetachForJump();
            _rigidbody2D.rotation = startingRotation;
            groundNormalOG = -startingGravityDirection;
            isJumping = true;
            _rigidbody2D.AddForce(jumpDir * _jumpForce, ForceMode2D.Impulse);
            _jumpSfx.Play();
            return;
        }

        if (isJumping || !TryGetGroundNormal(out Vector2 groundNormal, out _))
        {
            return;
        }

        isJumping = true;
        _rigidbody2D.AddForce(groundNormal * _jumpForce, ForceMode2D.Impulse);
        _jumpSfx.Play();
    }

    public float GetHorizontalSpeed()
    {
        Vector2 tangent = GetSurfaceTangent(groundNormalOG);
        return Vector2.Dot(_rigidbody2D.linearVelocity, tangent);
    }

    public void ResetMovementState()
    {
        horizontalInput = 0f;
        groundNormalOG = transform.up;
        isJumping = false;
        isGrounded = false;
        waitingForGrappleLanding = false;
        hasLeftGroundAfterGrapple = false;
        oneSideProbeDuration = 0f;
    }


    ///
    /// Gizmos
    /// 

    private void OnDrawGizmosSelected()
    {
        Vector2 gravityDirection = GetRotatedGravityDirection();
        if (gravityDirection == Vector2.zero)
            gravityDirection = Vector2.down;

        Vector2 center = _groundCheck.position;

        for (int i = -1; i <= 1; i++)
            DrawGroundProbe(center + (Vector2)transform.right * (i * _groundProbeOffset), gravityDirection);
    }

    private void DrawGroundProbe(Vector2 origin, Vector2 gravityDirection)
    {
        bool validHit = TryGetGroundHit(origin, gravityDirection, out RaycastHit2D hit);
        Vector2 end = hit.collider != null ? hit.point : origin + gravityDirection * GetGroundProbeDistance();

        Gizmos.color = validHit ? Color.green : Color.red;
        Gizmos.DrawLine(origin, end);
        Gizmos.DrawSphere(origin, 0.035f);
    }
}