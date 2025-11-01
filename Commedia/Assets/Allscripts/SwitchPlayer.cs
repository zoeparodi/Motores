using UnityEngine;
using static UnityEditor.SceneView;

public class SwitchPlayer : MonoBehaviour
{
    CameraFollow _camera;
    DanteController _controller;   
    Player3Controller _controller3;
    Player2Controller _controller2;
    private enum characters {dante, virgilio, beatriz };
    private characters _changes;

    void Start()
    {
        _changes = characters.dante;
        _camera = GameObject.Find("CameraPivot").GetComponent<CameraFollow>();
        _controller = GameObject.Find("Dante").GetComponent<DanteController>();
        _controller3 = GameObject.Find("Virgilio").GetComponent<Player3Controller>();
        _controller2 = GameObject.Find("Beatriz").GetComponent<Player2Controller>();
    }


    void Update()
    {


        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            _changes = characters.dante;
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            _changes = characters.beatriz;
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            _changes = characters.virgilio;
        }

        Switch();
    }


    void Switch()
    {

        switch (_changes)
        {
            case characters.dante:
                _camera._target = GameObject.Find("Dante").GetComponent<Transform>();
                _controller._playerController = true; 
                _controller3._playerController = false;
                _controller2._playerController = false;
                break;
            case characters.beatriz:
                _camera._target = GameObject.Find("Beatriz").GetComponent<Transform>();
                _controller._playerController = false;
                _controller3._playerController = false;
                _controller2._playerController = true;

                break;
            case characters.virgilio:
                _camera._target = GameObject.Find("Virgilio").GetComponent<Transform>();
                _controller._playerController = false;
                _controller2._playerController = false;
                _controller3._playerController = true;
                break;

            default :

                _changes = characters.dante;
                /*_camera._target = GameObject.Find("Dante").GetComponent<Transform>();
                _controller3._playerController = false;
                _controller2._playerController = false;
                _controller._playerController = true;*/
                break;
        }


    }
}
   