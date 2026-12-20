using UnityEngine;

public class FishClick : MonoBehaviour
{
    public GameHandler gameHandler; 

    void OnMouseDown()
    {
        if (gameHandler != null) gameHandler.AddSocial();
    }
}