using UnityEngine;

public struct ItemUseContext
{
    public Player User { get; }
    public Vector2 FacingDirection { get; }

    public ItemUseContext(Player user, Vector2 facingDirection)
    {
        User = user;
        FacingDirection = facingDirection.sqrMagnitude > 0.0001f
            ? facingDirection.normalized
            : Vector2.down;
    }
}

public abstract class ItemEffect : ScriptableObject
{
    
    public abstract bool TryExecute(ItemUseContext context);
}