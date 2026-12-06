using UnityEngine;

public class InstructionPopup : MonoBehaviour
{

    public BallLauncher launcher;
    public GameObject instructionScreen;

    void Start()
    {
        instructionScreen.SetActive(true);
        launcher.enabled = false;
    }
    public void StartGame()
    {
        instructionScreen.SetActive(false);
        launcher.enabled = true;
    }
}
