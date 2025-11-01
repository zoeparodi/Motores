using UnityEngine;

public class FloatingText : MonoBehaviour
{
    Transform MainCam;
    Transform Unit;
    Transform WorldSpaceCanvas;

    public Vector3 offset;
    void Start()
    {
        MainCam = Camera.main.transform;
        Unit = transform.parent;
        WorldSpaceCanvas = GameObject.Find("WorldSpaceCanvas").GetComponent<Canvas>().transform;
        transform.SetParent(WorldSpaceCanvas);
    }

    void Update()
    {
        
    }
    private void LateUpdate()
    {
        transform.rotation = Quaternion.LookRotation(transform.position - MainCam.transform.position);
        transform.position = Unit.position + offset;
    }
}
