using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Script.UI
{
    public class DemoSceneRestart : MonoBehaviour
    {
        [SerializeField] private Button restartButton;

        private void Start()
        {
            // Автоматически находим кнопку если не назначена
            if (restartButton == null)
            {
                restartButton = GetComponentInChildren<Button>();
            }

            // Подписываемся на клик
            if (restartButton != null)
            {
                restartButton.onClick.AddListener(RestartScene);
            }
            else
            {
                Debug.LogError("Кнопка не найдена! Назначи её в инспекторе.");
            }
        }

        public void RestartScene()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        private void OnDestroy()
        {
            if (restartButton != null)
            {
                restartButton.onClick.RemoveListener(RestartScene);
            }
        }
    }
}