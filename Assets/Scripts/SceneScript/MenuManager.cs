using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && SceneManager.GetActiveScene().name == "Game Scene")
        {
            SceneManager.LoadScene("Menu Scene");
        }
    }
    public void GoToGame()
    {
        SceneManager.LoadScene("Game Scene");
    }
}
