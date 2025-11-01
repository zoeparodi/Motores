using UnityEngine;

public abstract class AbstractSelect : MonoBehaviour
{
    public Renderer[] TargetRenderer;
    public Material[] select;
    public Material[] deselect;
    private void OnMouseEnter()
    {

        Selected();


    }

    private void OnMouseExit()
    {
        Deselected();
    }

    public virtual void Selected()
    {
        for (int i = 0; i < TargetRenderer.Length; i++)
        {
            TargetRenderer[i].material = select[i];
        }
    }
    public void Deselected()
    {
        for (int i = 0; i < TargetRenderer.Length; i++)
        {
            TargetRenderer[i].material = deselect[i];
        }


    }



}
