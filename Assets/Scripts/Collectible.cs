using UnityEngine;

/// <summary>
/// Put this on every coin. It spins and bobs the coin, and when the player
/// touches it, it tells the CollectionManager and removes itself.
/// </summary>
public class Collectible : MonoBehaviour
{
    [Header("Animation")]
    public float spinSpeed = 120f;      // degrees per second
    public float bobHeight = 0.15f;     // world units up/down
    public float bobSpeed = 2f;

    [Header("Pickup")]
    [Tooltip("Radius of the trigger added automatically if the coin has no collider (local units).")]
    public float pickupRadius = 0.5f;
    public AudioClip pickupSound;
    [Range(0f, 1f)] public float pickupVolume = 0.8f;

    Vector3 startPosition;
    float bobOffset;
    bool collected;

    void Awake()
    {
        // The coin prefab has no collider, so add a trigger sphere.
        Collider col = GetComponent<Collider>();
        if (col == null)
        {
            SphereCollider sphere = gameObject.AddComponent<SphereCollider>();
            sphere.radius = pickupRadius;
            col = sphere;
        }
        col.isTrigger = true;

        startPosition = transform.position;
        bobOffset = Random.Range(0f, Mathf.PI * 2f); // so coins don't bob in sync
    }

    void Update()
    {
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);
        float y = Mathf.Sin(Time.time * bobSpeed + bobOffset) * bobHeight;
        transform.position = startPosition + new Vector3(0f, y, 0f);
    }

    void OnTriggerEnter(Collider other)
    {
        if (collected || !IsPlayer(other)) return;
        collected = true;

        if (pickupSound != null)
            AudioSource.PlayClipAtPoint(pickupSound, transform.position, pickupVolume);

        if (CollectionManager.Instance != null)
            CollectionManager.Instance.Collect();

        Destroy(gameObject);
    }

    static bool IsPlayer(Collider other)
    {
        return other.CompareTag("Player")
            || other.GetComponentInParent<FirstPersonMovement>() != null;
    }
}
