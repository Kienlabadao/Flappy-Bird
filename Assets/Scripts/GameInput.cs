using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[AutoStaticsCleanup]
public partial class GameInput : MonoBehaviour {
    public static GameInput Instance { get; private set; }

    public event EventHandler OnFlyAction;
    public event EventHandler OnMenuAction;

    private PlayerInputActions playerInputActions;

    private void Awake() {
        if (Instance != null) {
            Debug.LogError("There is more than one GameInput instance!");
        }
        Instance = this;

        playerInputActions = new PlayerInputActions();
        playerInputActions.Player.Enable();

        playerInputActions.Player.Fly.performed += Fly_performed;
        playerInputActions.Player.Menu.performed += Menu_performed;
    }

    private void OnDestroy() {
        playerInputActions.Player.Fly.performed -= Fly_performed;
        playerInputActions.Player.Menu.performed -= Menu_performed;

        playerInputActions.Dispose();
        playerInputActions.Disable();
    }

    private void Menu_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj) {
        OnMenuAction?.Invoke(this, EventArgs.Empty);
    }

    private void Fly_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj) {
        OnFlyAction?.Invoke(this, EventArgs.Empty);
    }
}
