using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject _Exit1;
    [SerializeField] private GameObject _gameObject;

    private void Start()
    {
        _Exit1.SetActive(false);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;   // 일시정지(0) 상태가 씬 로드 후에도 유지되므로 복구
        SceneManager.LoadScene("SampleScene");
    }

    public void LoadImage()
    {
        _gameObject.SetActive(false);
        _Exit1.SetActive(true);
    }
    
}
