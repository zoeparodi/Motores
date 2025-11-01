using UnityEngine;
using UnityEngine.EventSystems;


namespace GamesbyLuisMoltrasio
{

public abstract class AbstractScroll : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler

    {
        Camera _Cam;
        bool _move;
        [SerializeField] int _speed;
        [SerializeField] Vector3 _position;

        void Start()
        {
            _Cam = Camera.main;
        }


        void Update()
        {
            MoveMapUp(_position);

        }
        public void OnPointerEnter(PointerEventData eventData)
        {
            _move = true;

        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _move = false;


        }
        public void MoveMapUp(Vector3 dir)
        {
            if (_move)
            {
                _Cam.transform.position += dir * (Time.deltaTime * _speed);

            }
        }



    }

}
