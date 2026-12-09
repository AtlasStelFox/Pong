
using UnityEngine;


[RequireComponent(typeof(Collider2D))]
public class BouncyWall : MonoBehaviour
{
    [Tooltip("1 = rimbalzo perfetto (la pallina non perde energia), 0 = nessun rimbalzo.")]
    [Range(0f, 1f)]
    [SerializeField] private float wallBounciness = 1f;

    [Tooltip("0 = la pallina non viene rallentata né deviata dallo strisciamento sul muro.")]
    [Range(0f, 1f)]
    [SerializeField] private float wallFriction = 0f;

    private void Awake()
    {
        PhysicsMaterial2D material = new PhysicsMaterial2D("BouncyWall")
        {
            bounciness = wallBounciness,
            friction = wallFriction
        };

        foreach (Collider2D wallCollider in GetComponents<Collider2D>())
        {
            wallCollider.sharedMaterial = material;
        }
    }
}