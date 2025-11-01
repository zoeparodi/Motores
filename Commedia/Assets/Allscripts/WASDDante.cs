using UnityEngine;

public class WASDDante : MonoBehaviour
{
    private InputSystem_Actions _InputSystem_Actions;
    [SerializeField] CharacterController ChController;
    private Vector3 _movements;
    [SerializeField] Animator _animator;
    float _x;
    float _z;
    float _y;
    public bool WASDcontroller;
    private Camera mainCam;
    Vector3 camForward;
    Vector3 camRight;
    Vector3 finalMovement;
    [SerializeField] private float _playerSpeed;
    private float _normalizedSpeed;

    private void Awake()
    {
        _InputSystem_Actions = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        _InputSystem_Actions.Enable();

    }

    void Start()
    {
        ChController = GameObject.Find("Dante").GetComponent<CharacterController>();
        mainCam = GameObject.Find("Main Camera").GetComponent<Camera>();
    }

    
    void Update()
    {
        Inputs();
        Movements();
    }

    private void LateUpdate()
    {
        CamDirecction();
        Animations();
    }
    public void Inputs()
    {
        _x = _InputSystem_Actions.Player.Move.ReadValue<Vector2>().x;
        _z = _InputSystem_Actions.Player.Move.ReadValue<Vector2>().y;
        _y = 0f;

        _movements = new Vector3(_x, _y, _z).normalized;




    }
    public void Movements()
    {

        if (WASDcontroller)
        {
            finalMovement = (_movements.x * camRight + _movements.z * camForward);

            ChController.transform.LookAt(ChController.transform.position + finalMovement);
            ChController.Move(finalMovement * _playerSpeed * Time.deltaTime);


        }

    }
    public void CamDirecction()
    {
        if (mainCam != null)
        {
            camForward = mainCam.transform.forward;
            camRight = mainCam.transform.right;

            camForward.y = 0f;
            camRight.y = 0f;
            camForward = camForward.normalized;
            camRight = camRight.normalized;
        }
    }
    public void Animations()
    {

        _normalizedSpeed = Mathf.InverseLerp(0, _playerSpeed, ChController.velocity.magnitude);
        _animator.SetFloat("speed", _normalizedSpeed);


    }

}
