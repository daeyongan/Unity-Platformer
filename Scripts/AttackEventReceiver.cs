using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackEventReceiver : MonoBehaviour
{
    public PlayerAttack playerAttack;

    //public void Awake()
    //{
    //    playerAttack = GetComponentInParent<PlayerAttack>(); // 이걸 안쓰면 직접 수동으로 할당 해줘야 함.
    //}

    public void AttackAHit()
    {
        if(playerAttack != null)
        {
            playerAttack.AttackAHit();
        }
    }

    public void AttackBHit()
    {
        if (playerAttack != null)
        {
            playerAttack.AttackBHit();
        }
    }

    public void AttackCHit()
    {
        if (playerAttack != null)
        {
            playerAttack.AttackCHit();
        }
    }

    public void AttackDHit()
    {
        if (playerAttack != null)
        {
            playerAttack.AttackDHit();
        }
    }

    public void JumpAttackHit()
    {
        if (playerAttack != null)
        {
            playerAttack.JumpAttackHit();
        }
    }

    public void SpecialAttackHit()
    {
        if (playerAttack != null)
        {
            playerAttack.SpecialAttackHit();
        }
    }

    public void SuperSpecialAttackHit()
    {
        if (playerAttack != null)
        {
            playerAttack.SuperSpecialAttackHit();
        }
    }
}
