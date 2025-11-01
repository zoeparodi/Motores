using UnityEngine;

public class ZoomTarget : MonoBehaviour
{
    [Range(0, 10)] private float _zoomSpeed = 10;
    [Range(0, 10)] private float _minZoomDistance = 4;
    [Range(0, 10)] private float _maxZoomDistance = 10;
    [SerializeField] float _currentDistance;
    Camera _Cam;
    void Start()
    {
        _Cam = Camera.main;
    }


    void Update()
    {
        ZoomInput();
    }
    private void LateUpdate()
    {
        Zoom(_currentDistance);
    }




    /// <summary>
    /// este metodo ingresa los valores de la ruedita del mouse
    /// </summary>
    /// <returns></returns>
    public float ZoomInput()
    {

        float scrollInput = Input.GetAxis("Mouse ScrollWheel");
        _currentDistance -= scrollInput * _zoomSpeed;
        _currentDistance = Mathf.Clamp(_currentDistance, _minZoomDistance, _maxZoomDistance);
        
        return _currentDistance;
    }



    /// <summary>
    /// Este metodo mueve el zoom con la variable Size de la camara ortografica
    /// </summary>
    /// <param name="newDistance"></param>
    public void Zoom(float newDistance)
    {
        if (_Cam.orthographic)
        {
            _Cam.orthographicSize = newDistance;
        }

    }
}




