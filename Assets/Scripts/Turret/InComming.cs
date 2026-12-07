using UnityEngine;

public class InComming : MonoBehaviour
{
    [SerializeField] private GameObject[] _gameObjects;
    [SerializeField] private LayerMask _layerMask;

 
    private void OnTriggerEnter2D(Collider2D other)
    {
        if ((_layerMask.value & (1 << other.gameObject.layer)) != 0)
        {
            foreach (GameObject gameObject in _gameObjects)
            {
                gameObject.SetActive(true);
            }
        }
    }

}
