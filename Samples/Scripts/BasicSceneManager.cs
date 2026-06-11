using UnityEngine;
using UnityEngine.SceneManagement;

namespace Alkibit.Templates.BasicScripts
{
    public class BasicSceneManager : MonoBehaviour
    {
        public void Restart() =>
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        public void NextLevel() =>
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);

        public void ChangeLevel(int number) =>
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + number);

        public void SetLevel(int number) =>
            SceneManager.LoadScene(number);

        public void Play() =>
            SceneManager.LoadScene(1);

        public void MainMenu() =>
            SceneManager.LoadScene(0);

        public void Quit()
        {
            Application.Quit();
            Debug.LogWarning("BasicSceneManager: Application cannot be quited in the editor.");
        }
    }
}