using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.GraphicsBuffer;

public class FollowTarget : MonoBehaviour
{
    public Transform target;
    [SerializeField] Vector3 offset;
    [Range(0, 1)] public float lerpValue;
    Camera _Cam;
    void Start()
    {
        if (target == null)
        {

            Debug.LogError("la camara necesita un objetivo");
            return;
        }
        _Cam = Camera.main;

    }


    void Update()
    {

    }
    private void LateUpdate()
    {
        SeguimientoTarget();

    }


    public void SeguimientoTarget()
    {
        if (target != null)
        {
            transform.position = Vector3.Lerp(transform.position, target.position + offset, lerpValue);

        }
        if (Input.GetKeyDown(KeyCode.F))
        {
            _Cam.transform.localPosition = Vector3.zero;

        }


    }
}
    
