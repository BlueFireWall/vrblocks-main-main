
#nullable enable

using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Animator))]
public class Hand : MonoBehaviour
{
    [SerializeField] private InputActionReference? gripAction;
    [SerializeField] private InputActionReference? triggerAction;

    private Animator? animator;

    private readonly string animatorGripParam = "Grip";
    private readonly string animatorTriggerParam = "Trigger";

    private void Start()
    {
        animator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (animator == null)
        {
            Debug.LogError("No animator found");
            return;
        }

        if (gripAction == null || triggerAction == null)
        {
            return;
        }

        float grip = gripAction.action.ReadValue<float>();
        float trigger = triggerAction.action.ReadValue<float>();

        animator.SetFloat(animatorGripParam, grip);
        animator.SetFloat(animatorTriggerParam, trigger);
    }
}
