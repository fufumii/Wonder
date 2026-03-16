using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GruzMother_AttackUpNDown : StateMachineBehaviour
{
    [SerializeField] BossController gruzMother;
    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        gruzMother = GameObject.FindGameObjectWithTag("Boss").GetComponent<BossController>();
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        gruzMother.AttackUpAndDown();
    }
}
