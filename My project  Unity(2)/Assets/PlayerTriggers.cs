using UnityEngine;

public class PlayerTriggers : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D c)
    {
        if (c.CompareTag("Parcel")) { GameManager.I.Collect(); Destroy(c.gameObject); }
        else if (c.CompareTag("Hazard")) GameManager.I.Restart();
        else if (c.CompareTag("Goal")) GameManager.I.TryDeliver();
    }
}