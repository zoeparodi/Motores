using TMPro.Examples;
using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] CharacterController _players;
    [SerializeField] float _sttopingDistance;
    [Range(0, 10)] public float moveSpeed;
    public Vector3 moveDirection = Vector3.zero;
    private float _gravity = 9.8f;
    private float _normalizedSpeed;
    [SerializeField] PlayerAnimations _anim;
    [SerializeField] PlayerControl _control;
    public bool isMoving = false;
    public void PlayerMovements(Vector3 _movingDir )
    {

        if (_players.isGrounded)
        {
            if (Vector3.Distance(transform.position, _movingDir ) > _sttopingDistance)
            {
                Vector3 directionXZ = _movingDir - transform.position;
                directionXZ.y = 0f;
                moveDirection = directionXZ.normalized * moveSpeed;
                _players.transform.LookAt(_players.transform.position + moveDirection);


            }
            else
            {
                moveDirection = Vector3.zero;
                Destroy(_control.currentpoint);
                isMoving = false;
            }
            moveDirection.y = 0f;
        }
        moveDirection.y -= _gravity;
        if (isMoving)
        {
            _players.Move(moveDirection * Time.deltaTime);
        }
        _normalizedSpeed = Mathf.InverseLerp(0, moveSpeed, _players.velocity.magnitude);
        
       

      
       _anim.Animations(_normalizedSpeed);
    }
}

