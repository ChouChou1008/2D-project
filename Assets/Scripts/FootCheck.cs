using UnityEngine;

public class FootCheck : MonoBehaviour
{
    [SerializeField] private Vector2 _boxOffset;
    [SerializeField] private Vector2 _boxSize;
    [SerializeField] private LayerMask _stepableLayer;
    [SerializeField] private LayerMask _groundLayer;

    private LayerMask _stepLayerMask;
    private Collider2D _stepCollider;

    [field: SerializeField] public bool IsGrounded { get; private set; }
    [field: SerializeField] public bool IsSteped { get; private set; }

    private void FixedUpdate() => IsSteped = TryStep();
    private void OnDrawGizmos() => DrawBoxGizmo();

    private bool TryStep()
    {
        bool isStep = false;

        Vector2 position = (Vector2)transform.position + _boxOffset;
        _stepCollider = Physics2D.OverlapBox(position, _boxSize, 0f, _stepableLayer);

        if (_stepCollider == null)
        {
            _stepLayerMask = 0;
            IsGrounded = false;
            return isStep;
        }

        _stepLayerMask = 1 << _stepCollider.gameObject.layer;
        IsGrounded = (_stepLayerMask & _groundLayer) != 0;

        isStep = true;
        return isStep;
    }

    private void DrawBoxGizmo()
    {
        Gizmos.color = Color.yellow;
        Vector2 position = (Vector2)transform.position + _boxOffset;
        Gizmos.DrawWireCube(position, _boxSize);
    }
}