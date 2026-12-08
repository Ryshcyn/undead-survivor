using UnityEngine;

/// <summary>
/// Manages the end-of-match victory/defeat panel and routes retry, character-reselect, and quit actions.
/// </summary>
public class Result : MonoBehaviour
{
    public GameObject[] titles;

    /// <summary>Displays the defeat banner.</summary>
    public void Lose()
    {
        titles[0].SetActive(true);
        titles[1].SetActive(false);
    }

    /// <summary>Displays the victory banner.</summary>
    public void Win()
    {
        titles[0].SetActive(false);
        titles[1].SetActive(true);
    }

    /// <summary>Restarts the match immediately with the current character.</summary>
    public void OnClickRetry()
    {
        GameManager.instance.GameRetry();
    }

    /// <summary>Returns to the character selection screen.</summary>
    public void OnClickReselect()
    {
        GameManager.instance.BackToCharSelect();
    }

    /// <summary>Exits the application.</summary>
    public void OnClickQuit()
    {
        GameManager.instance.QuitGame();
    }
}
