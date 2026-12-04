using UnityEngine;

public class UpDownTurret : MonoBehaviour
{
    [SerializeField] private float _speed;
    [SerializeField] private float _distance;
    
    private Vector3 _offset;

    private void Start()
    {
        _offset = transform.position;
    }
    private void Update()
    {
        float offset = Mathf.PingPong(Time.time * _speed, _distance);
        transform.position = new Vector3(_offset.x , _offset.y + offset, _offset.z);
    }
}
