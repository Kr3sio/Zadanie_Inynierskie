using System;
using System.Collections;
using UnityEngine;

public class Entity : MonoBehaviour
{
    protected Animator anim;
    protected Rigidbody2D rb;
    protected Collider2D col;


    [Header("Statistics")]
    [SerializeField] protected float maxHP;
    [SerializeField] protected float currentHP;
    [SerializeField] protected float DMG;

    [SerializeField] protected float attackSpeed;
    [SerializeField] protected float DEF;
    [SerializeField] protected float SPEED;


    public float MaxHp => maxHP; 
    public float CurrentHp => currentHP;
    public float Dmg => DMG;

    public float AttackSpeed => attackSpeed;
    public float Def => DEF;
    public float Speed => SPEED;

    [Header("Collision")]
    [SerializeField] private bool ObstacleDetection;
    [SerializeField] private LayerMask Obstacles;


    [Header("Attack details")]
    [SerializeField] protected float attackRadius;
    [SerializeField] protected Transform attackPoint;
    [SerializeField] protected LayerMask whatIsTarget;
    [SerializeField] protected float attackOffset;

    public float AttackOffset => attackOffset;
    public float AttackRadius => attackRadius;

    protected bool canMove = true;

    protected virtual void Awake()
    {

        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        anim = GetComponentInChildren<Animator>();

        currentHP = maxHP;

    }

    protected virtual void Update()
    {
        HandleMovement();
    }

    

    public void TakeDamage(float incomingDMG)
    {
        float calDMG = DMG - DEF;

        float totalDMG = Mathf.Max(1, calDMG);

        currentHP -= totalDMG;

        if (currentHP <= 0) Die();
    }

    public void TakeHealth(float incomingHealing)
    {
        currentHP = Mathf.Min(maxHP, currentHP + incomingHealing);
    }



    protected virtual void HandleMovement() { }

    public virtual void EnableMovement(bool enable)
    {

        canMove = enable;
    }

    protected virtual void HandleCollision() { }


    protected virtual void Die()
    {
        if (anim != null)  anim.enabled = false;
        col.enabled = false;

        Destroy(gameObject, 1);
    }

    private void OnDrawGizmos()
    {

        if (attackPoint != null) Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
    }

    public void SetAttackPoint(float radius,float offset)
    {
        attackRadius = radius;
        attackOffset = offset;

       
    }

    



    public void SetStats(float newMaxHp, float newDmg,float newAttackSpeed, float newSpeed, float newDef)
    {
        maxHP = newMaxHp;
        DMG = newDmg;
        attackSpeed = newAttackSpeed;
        SPEED = newSpeed;
        DEF = newDef;

       
        if (currentHP > maxHP)
        {
            currentHP = maxHP;
        }
    }

    public void SetCurrentHp(float newHp)
    {
        currentHP = Mathf.Clamp(newHp, 0, maxHP);
    }
}
