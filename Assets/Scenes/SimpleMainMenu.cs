using UnityEngine;
using UnityEngine.SceneManagement;

public class SimpleStartMenu : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene("Level1");
    }
}