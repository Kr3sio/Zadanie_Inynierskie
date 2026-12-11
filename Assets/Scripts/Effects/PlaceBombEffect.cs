using UnityEngine;

[CreateAssetMenu(fileName = "PlaceBombEffect", menuName = "System/Effects/Place Bomb")]
public class PlaceBombEffect : ItemEffect
{
    public Bomb bombPrefab;
    public float placeOffsetDistance = 0.6f;
    public float pushSpeed = 2.5f;

    public override bool TryExecute(ItemUseContext context)
    {
        if (bombPrefab == null || context.User == null) return false;

        Vector2 dir = context.FacingDirection.sqrMagnitude > 0.0001f
            ? context.FacingDirection.normalized
            : Vector2.down;

        Vector2 spawnPos = (Vector2)context.User.transform.position + dir * placeOffsetDistance;
        Bomb spawnedBomb = Instantiate(bombPrefab, spawnPos, Quaternion.identity);

        if (pushSpeed > 0f && spawnedBomb.TryGetComponent<Rigidbody2D>(out var rb))
        {
            rb.linearVelocity = dir * pushSpeed;
        }

        return true;
    }
}