using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public ARTapToPlace arTapToPlace;
    public Button playPauseButton;
    public Text playPauseButtonText;

    void Start()
    {
        if (playPauseButton != null)
            playPauseButton.onClick.AddListener(OnPlayPause);
    }

    void OnPlayPause()
    {
        if (arTapToPlace == null || arTapToPlace.spawnedObject == null) return;

        ExperimentController ec = arTapToPlace.spawnedObject.GetComponent<ExperimentController>();
        if (ec != null)
        {
            ec.TogglePlay();
            // Update button text based on state (assumes TogglePlay flips it)
            if (playPauseButtonText != null)
            {
                // This is a simple toggle text. For better UX you could query state.
                playPauseButtonText.text = (playPauseButtonText.text == "Play") ? "Pause" : "Play";
            }
        }
    }
}