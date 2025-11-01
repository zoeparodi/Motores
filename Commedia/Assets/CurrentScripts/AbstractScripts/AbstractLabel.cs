using UnityEngine;
using TMPro;

public class AbstractLabel : MonoBehaviour
{
    Transform MainCam;
    Transform Unit;
    Transform WorldSpaceCanvas;
    public string label;
    public TMP_Text _name;

    public Vector3 offset;
    void Start()
    {
        _name.text = label;
        MainCam = Camera.main.transform;
        Unit = transform.parent;
        WorldSpaceCanvas = GameObject.Find("WorldSpaceCanvas").GetComponent<Canvas>().transform;
        _name.transform.SetParent(WorldSpaceCanvas);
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
