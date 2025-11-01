using UnityEngine;


namespace GamesbyLuisMoltrasio
{

    public abstract class AbstractMClicks : MonoBehaviour

    {
        [SerializeField] LayerMask mask;
        public Transform player;
        [SerializeField, Range(0, 2)] int mouseButton;
        [SerializeField, Range(1, 10)] int _radius;
        float distance;

        void Start()
        {

        }


        void Update()
        {
            rightClick();
        }
        public virtual void rightClick()
        {
            if (Input.GetMouseButtonDown(mouseButton))

            {
                distance = Vector3.Distance(transform.position, player.position);

                if (distance < _radius)
                {
                    Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                    RaycastHit hit;
                    if (Physics.Raycast(ray, out hit))
                    {
                        if (hit.collider.gameObject == gameObject)
                        {
                            MouseClickAccion();

                        }


                    }
                }
                else
                {
                    Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                    RaycastHit hit;
                    if (Physics.Raycast(ray, out hit))
                    {
                        if (hit.collider.gameObject == gameObject)
                        {
                            Debug.Log("too far");
                        }
                    }
                }

            }



        }
        public virtual void MouseClickAccion()
        {

            StartAccion();


        }
        public virtual void StartAccion()
        {

        }
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, _radius);
        }
    }

}
