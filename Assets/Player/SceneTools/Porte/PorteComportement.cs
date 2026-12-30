using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PorteComportement : MonoBehaviour
{
    public string scene_name;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player"))
            return;
        int currentScene = SceneManager.GetActiveScene().buildIndex;

        UnlockLevel(currentScene);

        SceneManager.LoadScene(currentScene + 1);
    }
    void UnlockLevel(int currentScene)
    {
        int reachedIndex = PlayerPrefs.GetInt("ReachedIndex", 1);

        if (currentScene >= reachedIndex)
        {
            PlayerPrefs.SetInt("ReachedIndex", currentScene + 1);

            PlayerPrefs.SetInt(
                "UnlockedLevels",
                PlayerPrefs.GetInt("UnlockedLevels", 1) + 1
            );
            PlayerPrefs.Save();
        }
    }
}
