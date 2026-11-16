using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager I;
    public TMP_Text parcelText;
    public TMP_Text messageText;
    int total, collected;

    void Awake() => I = this;

    void Start()
    {
        total = GameObject.FindGameObjectsWithTag("Parcel").Length;
        UpdateUI();
        if (messageText) messageText.text = "";
    }

    public void Collect() { collected++; UpdateUI(); }

    public void TryDeliver()
    {
        if (collected < total)
        {
            if (messageText) messageText.text = "Collect all parcels first!";
            return;
        }
        if (messageText) messageText.text = "Delivery complete!";
        int next = SceneManager.GetActiveScene().buildIndex + 1;
        if (next > 0 && next < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(next);
    }

    public void Restart() =>
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

    void UpdateUI()
    {
        if (parcelText) parcelText.text = "Parcels " + collected + "/" + total;
    }
}