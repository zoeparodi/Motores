using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class CameraFollow : MonoBehaviour
{
    public Transform _target;
    [SerializeField] Vector3 offset;
    [Range(0, 1)] public float lerpValue;
    [Range(0, 5)] public float sensitivityX;
    [Range(0, 5)] public float sensitivityY;
    [Range(0, 10)] private float _zoomSpeed=10;
    [Range(0, 10)] private float _minZoomDistance=4;
    [Range(0, 10)] private float _maxZoomDistance=10;
    private float _x;
    private float _y;
    float currentDistance =5;
    [SerializeField] Camera myCamera;
    private GameObject wall;
    [SerializeField] LayerMask wallsObstruct;
    [SerializeField] LayerMask wallDetect;
    GameObject _currectWall;
    private void Awake()
    {

    }
    private void OnEnable()
    {

    }
    void Start()
    {
        if (_target == null)
        {

            Debug.LogError("la camara necesita un objetivo");
            return;
        }
         
    }


    void Update()
    {
        if (_target == null) return;
        if (wall != null)
        {
           
            SetTransparency(wall, 1.0f); 
            wall = null;
            

        }
        ZoomMove();
        MapMove();
        WallDetection();
        WallInactive();
    }

    private void LateUpdate()
    {
        if (_target != null)
        {
            transform.position = Vector3.Lerp(transform.position, _target.position + offset, lerpValue);
            //transform.LookAt(_target.position);
        }
    }
    public void MapMove()
    {
        if (Input.GetMouseButton(2))
        {
            offset.x += Input.GetAxis("Mouse X")*sensitivityX;
            offset.y += Input.GetAxis("Mouse Y")*sensitivityY;
           //offset = Quaternion.AngleAxis(Input.GetAxis("Mouse X") * sensitivityX, Vector3.up) * offset;
        }
        if (Input.GetMouseButton(1))
        {
            offset = new Vector3(-12, 17, -10);
        
        
        }
    }
    public void ZoomMove()
    {
        float scrollInput = Input.GetAxis("Mouse ScrollWheel");
        currentDistance -= scrollInput*_zoomSpeed;
        currentDistance = Mathf.Clamp(currentDistance, _minZoomDistance, _maxZoomDistance);
        
        if (myCamera.orthographic)
        {
            myCamera.orthographicSize = currentDistance;
        }
    }
    public void WallDetection()
    {
        Vector3 dir = (_target.transform.position-myCamera.transform.position).normalized;
        Ray ray = new Ray(myCamera.transform.position, dir);
        
        Debug.DrawRay(ray.origin, dir*300, Color.red);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, 300, wallsObstruct))
        {
            wall = hit.collider.gameObject;
            SetTransparency(wall, 0.3f);

        }
    }
    void SetTransparency(GameObject obj, float alpha)
    {
        Renderer renderer = obj.GetComponent<Renderer>();
        if (renderer != null)
        {
           
            Color color = renderer.material.color;
            color.a = alpha;
            renderer.material.color = color;
        }
    }
    void WallInactive()
    {
        if (_currectWall != null)
        {
            SetTransparency(_currectWall, 1.0f);
           
        }
        Ray ray2 = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit2;
        if (Physics.Raycast(ray2, out hit2, wallDetect))
        {
            if (hit2.collider.gameObject.layer == LayerMask.NameToLayer("Walls2"))
            {
               _currectWall = hit2.collider.gameObject;
                SetTransparency(_currectWall, 0.3f);
            }

        }


    }
}