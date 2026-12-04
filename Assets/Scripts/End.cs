using UnityEngine;

public class End : MonoBehaviour
{
    [SerializeField] private LayerMask _layerMask;
    [SerializeField] private GameObject _EndUI;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if ((_layerMask.value & (1 << other.gameObject.layer)) != 0)
        {
            Destroy(other.gameObject);
            _EndUI.SetActive(true);
        }
    }
}
