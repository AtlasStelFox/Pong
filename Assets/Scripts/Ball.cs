using System.Collections;
using UnityEngine;


[RequireComponent(typeof(Rigidbody2D))]
public class Ball : MonoBehaviour
{
    private const float LaunchAngle = 45f;

    [Header("Velocità")]
    [SerializeField] private float initialSpeed = 7f;
    [SerializeField] private float speedIncrease = 0.5f;
    [SerializeField] private float maxSpeed = 18f;

    [Header("Angoli")]
    [Tooltip("Angolo massimo (in gradi) con cui la pallina rimbalza dai bordi della racchetta.")]
    [SerializeField] private float maxBounceAngle = 60f;
    [Tooltip("Quota minima di velocità orizzontale, per evitare palline quasi verticali.")]
    [Range(0.1f, 0.5f)]
    [SerializeField] private float minHorizontalRatio = 0.25f;

    private Rigidbody2D rb;
    private Vector3 startPosition;
    private float currentSpeed;

    private Vector2 Velocity
    {
        get
        {
#if UNITY_6000_0_OR_NEWER
            return rb.linearVelocity;
#else
            return rb.velocity;
#endif
        }
        set
        {
#if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = value;
#else
            rb.velocity = value;
#endif
        }
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        startPosition = transform.position;
        currentSpeed = initialSpeed;
    }

    private void FixedUpdate()
    {
        Vector2 v = Velocity;
        if (v.sqrMagnitude < 0.0001f) return;
        float minX = currentSpeed * minHorizontalRatio;
        if (Mathf.Abs(v.x) < minX)
        {
            v.x = minX * (v.x >= 0f ? 1f : -1f);
        }

        Velocity = v.normalized * currentSpeed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.collider.TryGetComponent(out PaddleController _)) return;

        Bounds paddleBounds = collision.collider.bounds;

        float offset = (transform.position.y - paddleBounds.center.y) / paddleBounds.extents.y;
        offset = Mathf.Clamp(offset, -1f, 1f);

        float angle = offset * maxBounceAngle * Mathf.Deg2Rad;
        float directionX = Mathf.Sign(transform.position.x - paddleBounds.center.x);

        currentSpeed = Mathf.Min(currentSpeed + speedIncrease, maxSpeed);
        Velocity = new Vector2(Mathf.Cos(angle) * directionX, Mathf.Sin(angle)) * currentSpeed;
    }

    public void ResetAndLaunch(int direction, float delay)
    {
        StopAllCoroutines();
        StartCoroutine(LaunchRoutine(direction, delay));
    }


    public void Stop()
    {
        StopAllCoroutines();
        Velocity = Vector2.zero;
    }

    public void ResetToStart()
    {
        StopAllCoroutines();
        Velocity = Vector2.zero;
        currentSpeed = initialSpeed;
        transform.position = startPosition;
        rb.position = startPosition;
    }

    private IEnumerator LaunchRoutine(int direction, float delay)
    {
        Velocity = Vector2.zero;
        transform.position = startPosition;
        rb.position = startPosition;
        currentSpeed = initialSpeed;

        yield return new WaitForSeconds(delay);

        if (direction == 0) direction = Random.value < 0.5f ? -1 : 1;

        float verticalSign = Random.value < 0.5f ? -1f : 1f;
        float angle = LaunchAngle * verticalSign * Mathf.Deg2Rad;
        Velocity = new Vector2(Mathf.Cos(angle) * direction, Mathf.Sin(angle)) * currentSpeed;
    }
}
