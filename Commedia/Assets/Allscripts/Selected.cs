using UnityEngine;
using TMPro;
using Unity.VisualScripting;
public class Selected : MonoBehaviour
{
    public Renderer[] TargetRenderer;
    public Material[] select;
    public Material[] deselect;
     public Texture2D CursorTexture;
     public Vector2 Hotspot;
    public Texture2D CursorTexture2;
    public Vector2 Hotspot2;
   [SerializeField] protected LayerMask layerMask;
   [SerializeField]   private TMP_Text _Names;
    [SerializeField] string _name;
    CameraFollow _targetSlection;
    string _currentPlayer;
    void Start()
    {
        _Names.text = ""; 
        _targetSlection = GameObject.Find("CameraPivot").GetComponent<CameraFollow>();
    }

    
    void Update()
    {

        ClickObject();


    }
    private void OnMouseEnter()
    {
        ChangesFunction();
    }
    private void OnMouseExit()
    {
        BackFunction();
        
    }
    public virtual void ChangesFunction()
    {

        for (int i = 0; i < TargetRenderer.Length; i++)
        {
            TargetRenderer[i].material = select[i];
        }
        Cursor.SetCursor(CursorTexture, Hotspot, CursorMode.Auto);
        _Names.text = _name;
        _currentPlayer = _targetSlection._target.gameObject.name;
        
        switch (_currentPlayer)
        {
            case "Dante":
                DanteController dante;
                dante = GameObject.Find(_currentPlayer).GetComponent<DanteController>();
                dante.selecting = true;
                
                break;

            case "Beatriz":
                Player2Controller beatriz;
                beatriz = GameObject.Find(_currentPlayer).GetComponent<Player2Controller>();
                beatriz.selecting = true;



                break;

            case "Virgilio":
                Player3Controller virgilio;
                virgilio = GameObject.Find(_currentPlayer).GetComponent<Player3Controller>();
                virgilio.selecting = true;



                break;
            default:

                Debug.Log("No veo a nadie");
                break;
        
        
        }

    }

    public virtual void BackFunction()
    {
        for (int i = 0; i < TargetRenderer.Length; i++)
        {
            TargetRenderer[i].material = deselect[i]    ;
        }
        Cursor.SetCursor(CursorTexture2, Hotspot2, CursorMode.Auto);
        _Names.text = "";
        DanteController dante;
        dante = GameObject.Find("Dante").GetComponent<DanteController>();
        dante.selecting = false;
      
        Player2Controller beatriz;
        beatriz = GameObject.Find("Beatriz").GetComponent<Player2Controller>();
        beatriz.selecting = false;
        Player3Controller virgilio;
        virgilio = GameObject.Find("Virgilio").GetComponent<Player3Controller>();
        virgilio.selecting = false;

    }
    public virtual void ClickObject()
    { 
    
    
    }
}
