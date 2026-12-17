using UnityEngine;
using UnityEngine.Rendering;

public class WinState : MonoBehaviour
{
    [SerializeField] GameObject winScreen;
    [SerializeField] SpriteRenderer progressBar;

    [Header("Progress Bar Sprites")]
    [SerializeField] Sprite one25; 
    [SerializeField] Sprite two50; 
    [SerializeField] Sprite three75; 
    [SerializeField] Sprite four100; 
    public GameObject loseScreen;

    private float twentyFiveProgress;
    private float fiftyProgress;
    private float seventyFiveProgress;

    void Start()
    {
        // Calculate what the amount of pegs will be this level for progress bar progression
        twentyFiveProgress = transform.childCount * 0.75f;
        fiftyProgress = transform.childCount * 0.50f;
        seventyFiveProgress = transform.childCount * 0.25f;
    }

    void Update()
    {
        int winPegsLeft = transform.childCount;

        // Change sprite of the progress bar according to previous calcualted amounts
        if (winPegsLeft == 0)
        {
            progressBar.sprite = four100;
            winScreen.SetActive(true);
            loseScreen.SetActive(false);
        }
        else if (winPegsLeft <= seventyFiveProgress)
        {
            progressBar.sprite = three75;
        }
        else if (winPegsLeft <= fiftyProgress)
        {
            progressBar.sprite = two50;
        }
        else if (winPegsLeft <= twentyFiveProgress)
        {
            progressBar.enabled = true;
            progressBar.sprite = one25;
        }
        else
        {
            progressBar.enabled = false;
        }
    }
}
