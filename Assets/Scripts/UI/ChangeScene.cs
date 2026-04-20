using UnityEngine;
using UnityEngine.SceneManagement;

namespace UI
{
    public class ChangeScene : MonoBehaviour
    {
        public void GoToGameplay()
        {
            SceneManager.LoadScene(1);
        }

        public void GoToMenu()
        {
            SceneManager.LoadScene(0);
        }

        public void QuitGame()
        {
            Debug.Log("Quit Game");
            Application.Quit();
        }
    }
}
