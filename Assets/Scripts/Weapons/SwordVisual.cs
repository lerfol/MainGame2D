using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwordVisual : MonoBehaviour
{
    private static readonly int Attack = Animator.StringToHash(ATTACK);

    [SerializeField] private Sword sword;


    private Animator _animator;
    private const string ATTACK = "Attack";

    

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    private void Start()
    {
        sword.OnSwordSwing += Sword_OnSwordSwing;
    }

    private void Sword_OnSwordSwing(object sender, System.EventArgs e)
    {
        _animator.SetTrigger(Attack);
    }


    public void TriggerEndAttackAnimation()
    {
        sword.AttackColliderTurnOff();
    }

    private void OnDestroy()
    {
        sword.OnSwordSwing -= Sword_OnSwordSwing;
    }



}
