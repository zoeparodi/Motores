using UnityEngine;

public abstract class Door1 : MonoBehaviour
{
    public Transform doortoopen;
    public Vector3[] movements;
    [Range(0f, 10f)] public float radius;
    [Range(0f, 1f)] public float moveDuration;
    public string open;
    public string passWord;
    [SerializeField] Vector3 offsets;
    void Start()
    {
        Position();
    }

    
    void Update()
    {
        if (open == passWord)
        {
           
            transform.position = Vector3.Lerp(doortoopen.position, movements[1], moveDuration * Time.deltaTime);
        }
        else
        {
            doortoopen.position = Vector3.Lerp(doortoopen.position, movements[0], moveDuration * Time.deltaTime);
        }

    }

    private void OnDrawGizmos()
    {
        for (int i = 0; i < movements.Length; i++)
        {

            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere (movements[i], radius);
        }
    }
    void Position()
    {
      
            movements[0] = doortoopen.position;
            movements[1] = doortoopen.position + offsets;
        

    }
}
