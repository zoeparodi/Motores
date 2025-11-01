using TMPro;
using UnityEngine;


namespace GamesbyLuisMoltrasio
{

public class LimboBookFAbstract : AbstractMClicks

{

        [SerializeField] GameObject _dialoguePanel;
        [SerializeField] TMP_Text _dialogueText;
        [SerializeField, TextArea(4, 6)] string[] _dialogueLines;
        int dialogueIndex;
        public override void MouseClickAccion()
        {

            StartAccion();


        }


        public override void StartAccion()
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
                _dialogueText.text = string.Empty;
                dialogueIndex = 0;
                _dialoguePanel.SetActive(false);
                Time.timeScale = 1;

            }



        }


    }

}
