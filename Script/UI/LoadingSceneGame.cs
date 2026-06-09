using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Script.UI
{
    public class LoadingSceneGame : MonoBehaviour
    {
        [SerializeField] private SceneManager sceneManager;

        [SerializeField] private string [] sceneManagerNameLoadingScene;
        
        [SerializeField] private Button startGame;
        [SerializeField] private Button mainMenu;

        [SerializeField] private Button sellectedPlayer;
        [SerializeField] private Button sellectedBot;
        
        
        public Button GetSellectedBot() => sellectedBot;
        public Button GetSellectedPlayer() => sellectedPlayer;
        public Button GetMainMenu() => mainMenu;
        
        
    }
}