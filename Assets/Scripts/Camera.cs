using UnityEngine;

public class Camera : MonoBehaviour
{
    [SerializeField] private Camera _camera;
    [SerializeField] private GameObject _player;
    [SerializeField] private Vector3 _offset;
    
    
    private void Update()
    {
        FollowPlayer();
    }
    private void FollowPlayer()
    {
        if (_player != null)
        {
            Vector3 playerPos = _player.transform.position;
            transform.position = playerPos - _offset;   
        }
    }
}
