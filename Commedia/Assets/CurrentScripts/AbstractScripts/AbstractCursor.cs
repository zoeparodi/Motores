using UnityEngine;

public abstract class AbstractCursor : MonoBehaviour
{
    public Texture2D CursorTexture;
    public Vector2 Hotspot;
    public Texture2D CursorTexture2;
    public Vector2 Hotspot2;

    private void OnMouseEnter()
    {
        Cursor.SetCursor(CursorTexture, Hotspot, CursorMode.Auto);
    }
    private void OnMouseExit()
    {
        Cursor.SetCursor(CursorTexture2, Hotspot2, CursorMode.Auto);

    }


}
