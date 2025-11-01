using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallRx : MonoBehaviour
{
    [SerializeField] Camera myCamera;
    public Transform _target;
    private GameObject wall;
    [SerializeField] LayerMask wallDetect;
    void Start()
    {
        myCamera = Camera.main;
        if (_target == null)
        {

            Debug.LogError("la camara necesita un objetivo");
            return;
        }
        if (myCamera == null)
        {

            Debug.LogError("No hay camara");
            return;
        }
    }

   
    void Update()
    {
        if (wall != null)
        {

            SetTransparency(wall, 1.0f);
            wall = null;


        }
        WallDetection();
    }
    public void SetTransparency(GameObject obj, float alpha)
    {
        Renderer renderer = obj.GetComponent<Renderer>();
        if (renderer != null)
        {

            Color color = renderer.material.color;
            color.a = alpha;
            renderer.material.color = color;
        }
    }
    public void WallDetection()
    {
        Vector3 dir = (_target.transform.position- myCamera.transform.position).normalized;
        Ray ray = new Ray(myCamera.transform.position, dir);

        Debug.DrawRay(ray.origin, dir * 300, Color.red);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, 300, wallDetect))
        {
            wall = hit.collider.gameObject;
            Debug.Log(wall.gameObject.name);
            SetTransparency(wall, 0.3f);

        }
    }

}
