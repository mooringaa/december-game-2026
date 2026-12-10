using UnityEngine;

/// <summary>
/// Dropped item in the world. Needs a Collider2D (Is Trigger) and a SpriteRenderer.
/// Collected when an object with an ILootReceiver touches it.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class LootPickup : MonoBehaviour
{
    public LootItemData item;
    public float lifetime = 15f;
    public float bobHeight = 0.1f;
    public float bobSpeed = 3f;

    private SpriteRenderer _sprite;
    private Vector3 _startPos;

    public void Setup(LootItemData data)
    {
        item = data;
        if (_sprite == null) _sprite = GetComponentInChildren<SpriteRenderer>();
        if (_sprite != null && data.icon != null) _sprite.sprite = data.icon;
    }

    private void Awake()
    {
        _sprite = GetComponentInChildren<SpriteRenderer>();
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void Start()
    {
        _startPos = transform.position;
        if (lifetime > 0f) Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        transform.position = _startPos + Vector3.up * (Mathf.Sin(Time.time * bobSpeed) * bobHeight);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        var receiver = other.GetComponentInParent<ILootReceiver>();
        if (receiver == null || item == null) return;
        receiver.ApplyLoot(item);
        Destroy(gameObject);
    }
}
