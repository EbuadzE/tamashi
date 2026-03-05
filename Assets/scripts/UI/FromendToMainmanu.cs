using UnityEngine;
using UnityEngine.SceneManagement;

public class FromendToMainmanu : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void ReturnToMenu()
    {
        SceneManager.LoadScene(0);
    }
}
