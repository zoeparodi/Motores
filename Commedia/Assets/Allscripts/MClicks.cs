using System;
using System.Collections;
using TMPro;
using UnityEngine;

    
namespace GamesbyLuisMoltrasio
{
    public class MClicks : MonoBehaviour
    {
        [SerializeField] LayerMask mask;
        public Transform player;
        [SerializeField, Range (0,2)] int  mouseButton;
        [SerializeField] GameObject _dialoguePanel;
        [SerializeField] TMP_Text _dialogueText;
        [SerializeField, TextArea(4, 6)] string[] _dialogueLines;
        int dialogueIndex;
        [SerializeField, Range(1, 10)] int _radius;
        float distance;
       
        
        void Start()
        {


        }
    void Update()
    {
            rightClick();

           
    }

   public void rightClick()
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
                
                _dialoguePanel.SetActive(true);
                Time.timeScale = 0;
                



            if (_dialogueLines.Length > dialogueIndex)
            {

                _dialogueText.text = string.Empty;
                _dialogueText.text = _dialogueLines[dialogueIndex];
                 dialogueIndex++;
                

            }
            else
            { 
           
            dialogueIndex = 0;
            _dialoguePanel.SetActive(false);
            Time.timeScale = 1;
            
            }
          
        
        
        }
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, _radius);
        }


    }
    
}
