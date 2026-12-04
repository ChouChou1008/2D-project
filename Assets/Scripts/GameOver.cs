using TMPro;
using UnityEngine;

public class GameOver : MonoBehaviour
{
    [SerializeField] private LayerMask _layerMask;
    [SerializeField] private GameObject _gameOverUI;
    [SerializeField] private TextMeshProUGUI _Text;

    private static int _counter;
    private string[] gameOverUIStrings = {"어? 벌써 죽었어?",
        "방금 그게 최선이야?",
        "혹시 죽으려고 들어온 거야?",
        "괜찮아. 익숙해지면 더 못할 거야."
    };
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if(_counter >= gameOverUIStrings.Length) _counter = 0;
        if ((_layerMask.value & (1 << other.gameObject.layer)) != 0)
        {
            Destroy(other.gameObject);
            _gameOverUI.SetActive(true);
            _Text.text = gameOverUIStrings[_counter];
            _counter++;
        }
    }
}
