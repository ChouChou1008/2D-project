using UnityEngine;
using UnityEngine.InputSystem;

public class Setting : MonoBehaviour
{
    [SerializeField] private InputAction _input;
    [SerializeField] private PlayerController _player;
    [SerializeField] private GameObject _UI;

    private void OnEnable()  => _input.Enable();
    private void OnDisable() => _input.Disable();

    private void Update()
    {
        if (_input.WasPressedThisFrame())
        {
            bool pause = !_UI.activeSelf;      // UI가 꺼져 있으면 → 일시정지

            _UI.SetActive(pause);
            _player.enabled = !pause;
            Time.timeScale = pause ? 0f : 1f;  // 게임 전체 정지
        }
    }
}