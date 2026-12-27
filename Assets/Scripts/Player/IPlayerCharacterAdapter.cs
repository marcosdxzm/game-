using UnityEngine;

public interface IPlayerCharacterAdapter
{
    Transform Root { get; }
    Animator Animator { get; }
    void SetLocomotion(float speed);
    void PlayAction(string actionName);
}
