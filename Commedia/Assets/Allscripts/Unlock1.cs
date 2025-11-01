using UnityEngine;

public class Unlock1 : MonoBehaviour
{
    Door1 MovDoor1;
    public string puerta;
    public bool inside;
    
    void Start()
    {
        MovDoor1 = GameObject.Find(puerta).GetComponent<Door1>();
    }


    void Update()
    {
        
    }

    private void OnTriggerStay(Collider other)
    
    {
        if (other.gameObject.tag == "Virgilio")
        {
            inside=true;
            if (Input.GetKeyDown(KeyCode.E) & inside==true)
            {
                MovDoor1.open = MovDoor1.passWord;
            }
            
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Virgilio")
        {
            inside=false;
            
            MovDoor1.open = "";
            
        }
    }
  

}
