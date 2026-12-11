using UnityEngine;


[CreateAssetMenu(fileName = "HealEffect", menuName = "System/Effects/Heal Effect")]
public class HealthItemEffect : ItemEffect
{
    [Min(1)]
    public int heal = 25;
    public GameObject healVfxPrefab;

    public AudioClip healSound;


    public override bool TryExecute(ItemUseContext context)
    {
        if (context.User == null) return false;

        Player player = context.User;

        

        if (player.CurrentHp >= player.MaxHp)
        {
            Debug.Log("Gracz ma już pełne HP - nie zużyto mikstury.");
            return false;
        }

        player.TakeHealth(heal);

        if (healVfxPrefab != null)
        {
            Instantiate(healVfxPrefab, context.User.transform.position, Quaternion.identity, context.User.transform);
        }

        if (healSound != null)
        {
            AudioSource.PlayClipAtPoint(healSound, context.User.transform.position);
        }

        return true;
    }
}
