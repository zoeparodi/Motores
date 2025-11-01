using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class Ligh1Selected : Selected  
{
    public Unlock1 unlock1;
    

    
   
  
    public  override void ClickObject()
    {
        if (Input.GetMouseButtonDown(0))

        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit,layerMask)) 
            {
                if (hit.collider.gameObject == gameObject)
                {
                   // unlock1.ChangeLock();
                }
                if (hit.collider.gameObject != gameObject)
                {
                    //unlock1.unLock = false;
                
                }

            }
        }
    }
   
}
