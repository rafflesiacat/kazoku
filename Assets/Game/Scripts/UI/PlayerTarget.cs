using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerTarget : MonoBehaviour, IPointerClickHandler
{
    [Header("Player Ownership")]
    [SerializeField] private bool isPlayer;

    public bool IsPlayer => isPlayer;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left)
            return;

        if (GameManager.Instance == null)
            return;

        GameManager.Instance.HandlePlayerClick(this);
    }
}
