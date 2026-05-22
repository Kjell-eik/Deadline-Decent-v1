using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace DeadlineDescent
{
    public class MenuController : MonoBehaviour
    {
        private void Update()
        {
            if (Keyboard.current == null)
            {
                return;
            }

            if (Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.enterKey.wasPressedThisFrame)
            {
                StartGame();
            }
        }

        public void StartGame()
        {
            Debug.Log("Main menu start selected.");
            SceneManager.LoadScene("GameScene");
        }

        public void ExitGame()
        {
            Debug.Log("Exit requested.");
            Application.Quit();
        }
    }
}
