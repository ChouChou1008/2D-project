using UnityEngine;
using UnityEngine.Tilemaps;

public class TurretOut : MonoBehaviour
{
    [SerializeField] private LayerMask _playerLayer;
    private Tilemap _tilemap;
    
    private void Awake() => _tilemap = GetComponent<Tilemap>();
    private void Start()
    {
        Color color = _tilemap.color;
        color.a = 0f;
        _tilemap.color = color;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if ((_playerLayer.value & (1 << collision.gameObject.layer))!=0)
        {
            Color color = _tilemap.color;
            color.a = 1f;
            _tilemap.color = color;
        }
    }
}
