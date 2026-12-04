using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] private Image _image;
    [SerializeField] private GameObject _gameObject;

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoadImage()
    {
        _image.enabled = true;
        _gameObject.SetActive(false);
    }
}
