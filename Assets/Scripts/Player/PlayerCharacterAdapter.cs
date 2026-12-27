using UnityEngine;

public class PlayerCharacterAdapter : MonoBehaviour, IPlayerCharacterAdapter
{
    [SerializeField] private Animator animator;

    public Transform Root => transform;
    public Animator Animator => animator;

    public virtual void SetLocomotion(float speed)
    {
        if (animator == null)
        {
            return;
        }

        foreach (AnimatorControllerParameter parameter in animator.parameters)
        {
            if (parameter.name == "Speed" && parameter.type == AnimatorControllerParameterType.Float)
            {
                animator.SetFloat("Speed", speed);
                return;
            }
        }
    }

    public virtual void PlayAction(string actionName)
    {
        if (animator == null || string.IsNullOrEmpty(actionName) || animator.runtimeAnimatorController == null)
        {
            return;
        }

        int stateHash = Animator.StringToHash(actionName);
        for (int layer = 0; layer < animator.layerCount; layer++)
        {
            if (animator.HasState(layer, stateHash))
            {
                animator.Play(stateHash, layer);
                return;
            }
        }
    }
}
