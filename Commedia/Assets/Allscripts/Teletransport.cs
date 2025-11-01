using UnityEngine;

public class Teletransport : MonoBehaviour
{
    [SerializeField] Transform _destiny;
    CharacterController ChControl;

    [Header("Name of GameObject who can enter"), SerializeField] string _GameobjectName;
    void Start()
    {
     
        ChControl = GameObject.Find(_GameobjectName).GetComponent<CharacterController>(); 
    }

   
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(_GameobjectName))
        {
            ChControl.enabled = false;
            other.transform.position = _destiny.position;
            ChControl.enabled = true;
        }
    }
}
