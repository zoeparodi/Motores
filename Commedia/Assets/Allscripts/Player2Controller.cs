using Microsoft.Unity.VisualStudio.Editor;
using UnityEngine;
using UnityEngine.InputSystem.XR;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class Player2Controller : MonoBehaviour
{
    [Range(0, 10)] public float moveSpeed;
    private Vector3 _targetPosition;
    public bool _playerController;
   
    [SerializeField, Range(0, 50)] int _walkRange;
    [SerializeField] LayerMask layerMask;
    Camera _currentCamera;
    [SerializeField] ParticleSystem clickEffect;
    private AudioManager _audioManager;
    [SerializeField] string _clipName;
    [SerializeField] CharacterController _characterController;
    [SerializeField] float _sttopingDistance;
    private Vector3 moveDirection = Vector3.zero;
    private float _gravity = 9.8f;
    private float _normalizedSpeed;
    [SerializeField] Animator _animator;
    [SerializeField] GameObject point;
    GameObject currentpoint;
    public bool selecting;

    void Start()
    {
        _audioManager = GameObject.Find("Sounds").GetComponent<AudioManager>();
        _targetPosition = transform.position;
       _currentCamera = Camera.main;
        if (_currentCamera == null)
        {
            Debug.Log("no se encontro la actual camara");
        
        
        }
    }

    
    void Update()
    {
        // 
        if (_currentCamera == null || !_currentCamera.gameObject.activeInHierarchy)
        {
          
            _currentCamera = Camera.main;
        }



        if (_playerController)
        {
            if (Input.GetMouseButtonDown(0) && _currentCamera != null)

            {

                    Ray ray = _currentCamera.ScreenPointToRay(Input.mousePosition);
                    RaycastHit hit;


                    if (Physics.Raycast(ray, out hit, _walkRange))
                    {

                    if (selecting == false)
                    {
                        //Instantiate(clickEffect, hit.point, clickEffect.transform.rotation);
                        //currentpoint = Instantiate(point, hit.point, point.transform.rotation);
                    }
                        _audioManager.Sounds(_clipName);
                        //Debug.Log(hit.point);
                        _targetPosition = hit.point;
                        _targetPosition.y = transform.position.y;

                    

                    }

                   
            }
            MoveCharacter();

        }
        
    }
    void MoveCharacter()
    {
       
        if (_characterController.isGrounded)
        {
            if (Vector3.Distance(transform.position, _targetPosition) > _sttopingDistance)
            {
                Vector3 directionXZ = _targetPosition - transform.position;
                directionXZ.y = 0f;
                moveDirection = directionXZ.normalized * moveSpeed;
                _characterController.transform.LookAt(_characterController.transform.position + moveDirection);

               
            }
            else 
            {
                moveDirection = Vector3.zero;
                if (currentpoint != null)
                {
                    Destroy(currentpoint);
                }
            }
            moveDirection.y = 0f;
        }
        moveDirection.y -= _gravity;
       _characterController.Move(moveDirection * Time.deltaTime);
        Animations();

    }
    public void Animations()
    {

        _normalizedSpeed = Mathf.InverseLerp(0, moveSpeed, _characterController.velocity.magnitude);
        _animator.SetFloat("speed", _normalizedSpeed);


    }
}
