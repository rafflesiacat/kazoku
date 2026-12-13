using UnityEngine;
using UnityEngine.EventSystems;

public class FieldZoomClickHandler : MonoBehaviour, IPointerClickHandler
{
    public bool closePreviewOnClick = true;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (closePreviewOnClick)
        {
            CardView.CloseActiveFieldPreview();
        }
    }
}