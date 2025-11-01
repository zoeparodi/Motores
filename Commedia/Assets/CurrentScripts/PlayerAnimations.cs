using UnityEngine;

public class PlayerAnimations : MonoBehaviour
{
    [SerializeField] Animator _animator;
    public void Animations(float normalspeed)
    {

       
        _animator.SetFloat("speed", normalspeed);


    }
}
