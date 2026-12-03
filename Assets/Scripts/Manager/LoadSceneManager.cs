using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadSceneManager : MonoBehaviour
{
    public static LoadSceneManager instance;

    private void Awake()
    {
        if (instance != null) 
        { 
            Destroy(gameObject);
            return;      
        }
        instance = this;

    }

    public void LoadScene(string SceneName)
    {
        SceneManager.LoadScene(SceneName);
    }
    #region RestartGame

    public void RestartGame(string sceneName)
    {
        GameManager.instance.ChangeState(GameState.Playing);
        SceneManager.LoadScene(sceneName);
    }
    #endregion
}
