using UnityEngine;
using UnityEngine.EventSystems;

public class FeedZone : MonoBehaviour, IPointerClickHandler
{
    public GameHandler gameHandler;

    // This will run when the hover zone is clicked
    public void OnPointerClick(PointerEventData eventData)
    {
        if (gameHandler != null)
        {
            gameHandler.PlaceFood();
        }
    }
}
