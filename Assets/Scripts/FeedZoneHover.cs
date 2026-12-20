using UnityEngine;
using UnityEngine.EventSystems;

public class FeedZoneHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private GameObject feedSprite; // Assign your Canvas Image GameObject here

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (feedSprite != null) feedSprite.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (feedSprite != null) feedSprite.SetActive(false);
    }
}