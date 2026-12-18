using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitToVictory : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            SceneManager.LoadScene("Victory");
        }
    }
}