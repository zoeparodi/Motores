using UnityEngine;

public class PlayerControl : MonoBehaviour
{
    Camera _currentCamera;
    public bool isActive;
    [SerializeField, Range(0, 50)] int _walkRange;
    private Vector3 _targetPosition;
    [SerializeField] PlayerMovement _playerMovement;
    [SerializeField] LayerMask _layerMask;
    [SerializeField] GameObject point;
    public GameObject currentpoint;
    [SerializeField] Vector3 offsetPoint;
  
    void Start()
    {
        
       
        _currentCamera = Camera.main;
        if (_currentCamera == null)
        {
            Debug.Log("can not find current camera");


        }
    }


    void Update()
    {
        if (isActive)
        {
            if (Input.GetMouseButtonDown(0) && _currentCamera != null)

            {
                _playerMovement.isMoving = true;
                if (currentpoint != null)
                { 
                Destroy(currentpoint);
                
                }
                Ray ray = _currentCamera.ScreenPointToRay(Input.mousePosition);
                RaycastHit hit;


                if (Physics.Raycast(ray, out hit, _walkRange, _layerMask))
                {



                    _targetPosition = hit.point;

                    currentpoint = Instantiate(point, hit.point + offsetPoint, point.transform.rotation);


                }


            }
            
            _playerMovement.PlayerMovements(_targetPosition);
        }
    }
}
