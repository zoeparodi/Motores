using UnityEngine;


namespace GamesbyLuisMoltrasio
{

public class SwordLimboFromAbstract : AbstractMClicks

{
        bool _opening;
        [SerializeField] LimboDoor _door;
        public override void MouseClickAccion()
        {

            StartAccion();
            _opening = !_opening;

        }
        public override void StartAccion()
        {
            if (_door != null)
            {   if (_opening)
                {
                    _door.open = _door.passWord;
                }
                else 
                {
                    _door.open = "";
                }
            }
            else 
            {
                Debug.Log(" there is a reference missing in SwordLimboFromAbstract");
            }


        }

    }

}
