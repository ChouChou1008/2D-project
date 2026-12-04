using UnityEngine;

public class TurretDown : MonoBehaviour
{
    [SerializeField] private LayerMask _playerLayerMask;

    [SerializeField] private Transform _wall;

    private bool _isDown;

    private void Start()
    {
        _isDown = false;
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if ((_playerLayerMask.value & (1 << other.gameObject.layer)) != 0)
        {
            _isDown = true;
        }
    }

    private void Update()
    {
        if (!_isDown) return;
        _wall.Translate(Vector3.down * 4f * Time.deltaTime);
    }
}
