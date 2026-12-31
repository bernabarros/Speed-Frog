using System.Collections.Generic;
using UnityEngine;

public class GrapplingHook : MonoBehaviour
{
    private const string GrapplingTag = "Grappling";

    [SerializeField] private LineRenderer _lR;
    [SerializeField] private float _length = 5f;
    [SerializeField] private float _pullSpeed = 12f;
    [SerializeField] private float _stopDistance = 0.2f;
    [SerializeField] private float _grapplePointLaunchSpeed = 12f;
    [SerializeField, Range(0f, 1f)] private float _wallNormalTolerance = 0.3f;
    [SerializeField, Range(0f, 1f)] private float _unattachedVisualScale = 0.25f;
    [SerializeField, Min(0.01f)] private float _lineExtendSpeed = 40f;
    [SerializeField, Min(0.01f)] private float _wallLineExtendSpeed = 250f;

    [SerializeField] private float _surfaceSkin = 0.02f;

    [SerializeField] private int _grappleDamage = 1;
    
    [SerializeField] private AudioSource _tongueSfx;

    private Rigidbody2D rb;
    private Collider2D playerCollider;
    private RotativeMovement movement;
    private GrappleColliderToggle colliderToggle;
    private bool isGrappling;
    private bool isAttached;
    private bool isLaunchTarget;
    private bool isAiming;
    private bool isShowingEnableTarget;
    private Vector2 anchor;
    private Vector2 surfaceNormal;
    private Vector2 launchDirection;
    private Vector2 aimDirection = Vector2.right;
    private float surfaceOffset;
    private float lineExtensionProgress = 1f;
    private float lineExtensionDistance;
    private float lineExtensionSpeed;
    private bool isExtendingLine;
    private bool isRetractingLine;
    private readonly List<RaycastHit2D> hitResults = new List<RaycastHit2D>();
    private readonly HashSet<Collider2D> hitEffectsAppliedWhileHeld = new HashSet<Collider2D>();

    public bool IsPulling => isGrappling;
    public bool IsAttached => isAttached;

    private Vector2 TargetPosition => anchor + surfaceNormal * surfaceOffset;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<Collider2D>();
        movement = GetComponent<RotativeMovement>();
        colliderToggle = GetComponent<GrappleColliderToggle>();

        _lR.useWorldSpace = true;
        _lR.positionCount = 2;
        _lR.enabled = false;
    }

    private void Update()
    {
        UpdateLine();
    }

    private void FixedUpdate()
    {
        if (isAttached) // so sai de uma superficie quando saltar, caso tenha usado lingua na parede
        {
            rb.position = TargetPosition;
            StopBody();
            return;
        }

        if (!isGrappling)
        {
            return;
        }

        Vector2 toTarget = TargetPosition - rb.position;
        float distance = toTarget.magnitude;

        StopBody();

        if (distance <= _stopDistance)
        {
            rb.position = TargetPosition;
            isGrappling = false;
            // se for trigger ou uma superficie que nao seja parede,
            // adiciona velocidade para o jogador continuar o movimento
            if (isLaunchTarget)
            {
                rb.linearVelocity = launchDirection * _grapplePointLaunchSpeed;
                movement.NotifyGrappleLaunch();
            }
            else
            {
                isAttached = true;
            }

            isLaunchTarget = false;
            return;
        }

        float step = Mathf.Min(_pullSpeed * Time.fixedDeltaTime, distance);
        rb.MovePosition(rb.position + toTarget / distance * step);
    }

    public void SetAimState(Vector2 direction, bool aiming)
    {
        if (direction.sqrMagnitude > 0.0001f)
        {
            aimDirection = direction.normalized;
        }

        if (!aiming)
        {
            isShowingEnableTarget = false;
            hitEffectsAppliedWhileHeld.Clear();
        }

        bool shouldAim = aiming && !isGrappling && !isAttached;
        if (shouldAim && !isAiming)
        {
            StartLineExtension(_length * _unattachedVisualScale, _lineExtendSpeed);
            _tongueSfx.Play();
        }
        else if (!shouldAim && isAiming)
        {
            isExtendingLine = false;
            isRetractingLine = true;
        }

        isAiming = shouldAim;
    }

    public void UseGrapple(Vector2 direction)
    {
        if (isGrappling || isAttached || direction.sqrMagnitude <= 0.0001f)
        {
            return;
        }

        direction.Normalize();
        aimDirection = direction;

        ContactFilter2D filter = new ContactFilter2D
        {
            useTriggers = true,
            useLayerMask = false
        };
        hitResults.Clear();
        int hitCount = Physics2D.Raycast(_lR.transform.position, direction, filter, hitResults, _length);

        // seleciona o objeto mais proximo atingido pelo raycast
        RaycastHit2D hit = default;
        float nearestDistance = float.PositiveInfinity;

        for (int i = 0; i < hitCount; i++)
        {
            RaycastHit2D candidate = hitResults[i];
            Transform target = candidate.collider.transform;
            if (target == transform || target.IsChildOf(transform))
            {
                continue;
            }

            bool isGrapplingTarget = HasGrapplingTag(target);
            bool isEnableTarget = colliderToggle.IsEnableTarget(target);
            bool isSwitch = candidate.collider.GetComponentInParent<Switch>() != null;

            if (candidate.collider.isTrigger && !isGrapplingTarget && !isEnableTarget && !isSwitch)
            {
                continue;
            }

            if (candidate.distance < nearestDistance)
            {
                hit = candidate;
                nearestDistance = candidate.distance;
            }
        }

        if (nearestDistance == float.PositiveInfinity)
        {
            return;
        }

        if (hitEffectsAppliedWhileHeld.Add(hit.collider))
        {
            Switch hitSwitch = hit.collider.GetComponentInParent<Switch>();
            if (hitSwitch != null)
            {
                hitSwitch.Activate();
            }

            EnemyHealth enemy = hit.collider.GetComponentInParent<EnemyHealth>();

            if (enemy != null)
            {
                enemy.TakeDamage(_grappleDamage);
            }

            colliderToggle.HandleGrappleHit(hit.collider);
        }

        isShowingEnableTarget = colliderToggle.IsEnableTarget(hit.collider.transform);
        if (isShowingEnableTarget)
        {
            anchor = hit.point;
        }

        // colliders sem a tag bloqueiam o grapple
        if (!HasGrapplingTag(hit.collider.transform))
        {
            return;
        }

        launchDirection = direction;
        anchor = hit.point;
        surfaceNormal = hit.normal.sqrMagnitude > 0.0001f ? hit.normal.normalized : -direction;
        isLaunchTarget = hit.collider.isTrigger || !IsAttachableSurface(surfaceNormal);
        if (!isLaunchTarget)
        {
            movement.AttachToSurface(surfaceNormal);
        }
        surfaceOffset = GetSurfaceOffset(surfaceNormal);
        isGrappling = true;
        float extensionSpeed = isLaunchTarget ? _lineExtendSpeed : _wallLineExtendSpeed;
        StartLineExtension(Vector2.Distance(_lR.transform.position, anchor), extensionSpeed);
        isAiming = false;
        isShowingEnableTarget = false;
        StopBody();
    }

    public void DetachForJump()
    {
        isAttached = false;
    }

    public void CancelGrapple()
    {
        isGrappling = false;
        isAttached = false;
        isLaunchTarget = false;
        isAiming = false;
        isShowingEnableTarget = false;
        isExtendingLine = false;
        isRetractingLine = false;
        hitEffectsAppliedWhileHeld.Clear();
        _lR.enabled = false;
    }

    private void StopBody()
    {
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
    }

    private void StartLineExtension(float distance, float speed)
    {
        lineExtensionProgress = 0f;
        lineExtensionDistance = distance;
        lineExtensionSpeed = speed;
        isExtendingLine = true;
        isRetractingLine = false;
    }

    private float GetSurfaceOffset(Vector2 normal)
    {
        Bounds bounds = playerCollider.bounds;
        return Mathf.Abs(normal.x) * bounds.extents.x
             + Mathf.Abs(normal.y) * bounds.extents.y
             + _surfaceSkin;
    }

    private bool IsAttachableSurface(Vector2 normal)
    {
        Vector2 gravity = Physics2D.gravity.normalized;
        bool isWall = Mathf.Abs(Vector2.Dot(normal, gravity)) <= _wallNormalTolerance;
        bool isCeiling = Vector2.Dot(normal, gravity) > 0.7f;

        return isWall || isCeiling;
    }

    private static bool HasGrapplingTag(Transform target)
    {
        while (target != null)
        {
            if (target.CompareTag(GrapplingTag))
            {
                return true;
            }

            target = target.parent;
        }

        return false;
    }

    private void UpdateLine()
    {
        bool showLine = isAiming || isGrappling || isAttached || isShowingEnableTarget || isRetractingLine;
        _lR.enabled = showLine;
        if (!showLine)
        {
            return;
        }

        Vector3 start = _lR.transform.position;
        Vector2 target = isGrappling || isAttached || isShowingEnableTarget
            ? anchor
            : (Vector2)start + aimDirection * (_length * _unattachedVisualScale);

        if (isExtendingLine)
        {
            lineExtensionProgress = Mathf.MoveTowards(
                lineExtensionProgress,
                1f,
                lineExtensionSpeed * Time.deltaTime / Mathf.Max(lineExtensionDistance, 0.001f));
            isExtendingLine = lineExtensionProgress < 1f;
        }
        else if (isRetractingLine)
        {
            lineExtensionProgress = Mathf.MoveTowards(
                lineExtensionProgress,
                0f,
                _lineExtendSpeed * Time.deltaTime / Mathf.Max(lineExtensionDistance, 0.001f));
            isRetractingLine = lineExtensionProgress > 0f;
        }

        Vector2 end = Vector2.Lerp(start, target, lineExtensionProgress);
        _lR.SetPosition(0, start);
        _lR.SetPosition(1, new Vector3(end.x, end.y, start.z));
    }
}