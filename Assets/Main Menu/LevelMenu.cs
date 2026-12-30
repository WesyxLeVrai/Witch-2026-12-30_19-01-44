using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelMenu : MonoBehaviour
{
    public Button[] buttons;

    private void Awake()
    {
        Debug.Log("Niveaux débloqués : " +
        PlayerPrefs.GetInt("UnlockedLevels", 1));
        int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevels", 1);
        for (int i = 0; i < buttons.Length; i++)
        {
            buttons[i].interactable = false;
            buttons[i].image.color = Color.red;
        }
        for (int i = 0;i < unlockedLevel; i++)
        {
            buttons[i].interactable = true;
            buttons[i].image.color = Color.white;
        }
    }
    public void OpenLevel(int level_index)
    {
        string level = "Level " + level_index.ToString();
        SceneManager.LoadScene(level);
    }
}
