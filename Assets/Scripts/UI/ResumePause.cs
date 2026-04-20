using UnityEngine;

namespace UI
{
    public class ResumePause : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameObject hud;
        [SerializeField] private GameObject pauseMenu;
    
        public void Resume()
        {
            Time.timeScale = 1;
            hud.SetActive(true);
            pauseMenu.SetActive(false);
        }
    }
}
