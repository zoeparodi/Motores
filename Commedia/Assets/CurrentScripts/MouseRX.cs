using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MouseRX : MonoBehaviour
{
    GameObject _currectWall;
    [SerializeField] LayerMask wallDetect;
    void Start()
    {
        
    }

    
    void Update()
    {
        WallInactive();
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
                _currectWall = hit2.collider.gameObject;
                SetTransparency(_currectWall, 0.3f);
          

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

}
