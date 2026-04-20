using UnityEngine;
using UnityEngine.InputSystem;
using Utilities;

public enum ToolMode
{
    Water,
    Magnet
}

public enum ToolAction
{
    None,
    Water,
    Recharge,
    Magnet,
}

public class PlayerManager : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionReference moveActionRef;
    [SerializeField] private InputActionReference interactActionRef;
    [SerializeField] private InputActionReference switchToolModeActionRef;
    [SerializeField] private InputActionReference toolActionRef;

    [Header("Variables")]
    [SerializeField] private float moveSpeed = 4f;
    
    [Header("References")]
    [SerializeField] private GameObject wateringTool;
    [SerializeField] private GameObject magnetTool;
    [SerializeField] private GameObject wateringToolPanel;
    [SerializeField] private GameObject magnetToolPanel;

    public static PlayerManager Instance;
    private CharacterController _characterController;
    
    private ToolMode Mode { get; set; }
    private bool IsTooling { get; set; }
    public ToolAction ToolAction { get; private set; }
    
    private void Awake()
    {
        // Singleton
        if (Instance == null)
        {
            Instance = this;
            _characterController = GetComponent<CharacterController>();
            Mode = ToolMode.Water;
            ToolAction = ToolAction.None;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnEnable()
    {
        interactActionRef.action.performed += OnInteract;
        switchToolModeActionRef.action.performed += OnSwitchMode;
        toolActionRef.action.started += OnStartTool;
        toolActionRef.action.canceled += OnStopTool;
    }

    private void OnDisable()
    {
        interactActionRef.action.performed -= OnInteract;
        switchToolModeActionRef.action.performed -= OnSwitchMode;
        toolActionRef.action.started -= OnStartTool;
        toolActionRef.action.canceled -= OnStopTool;
    }
    
    private void OnStartTool(InputAction.CallbackContext obj)
    {
        IsTooling = true;
    }

    private void OnStopTool(InputAction.CallbackContext obj)
    {
        IsTooling = false;
    }
    
    /**
     * Player interact on interactable object (plot)
     */
    private void OnInteract(InputAction.CallbackContext obj)
    {
        PlayerSensor.Instance.PlotController?.Interact();
    }
    
    /**
     * Change action mode (Water / Magnet)
     */
    private void OnSwitchMode(InputAction.CallbackContext obj)
    {
        Mode = Mode == ToolMode.Magnet ? ToolMode.Water : ToolMode.Magnet;
        bool isWater = Mode == ToolMode.Water;
        wateringTool.SetActive(isWater);
        wateringToolPanel.SetActive(isWater);
        magnetTool.SetActive(!isWater);
        magnetToolPanel.SetActive(!isWater);
    }
    
    /// <summary>
    /// Update player
    /// </summary>
    private void Update()
    {
        // Handle Movement
        Vector2 moveDirection = moveActionRef.action.ReadValue<Vector2>(); // Read move action values
        Vector3 movement = new Vector3(moveDirection.x, 0, moveDirection.y);
        movement.Normalize(); // Prevent faster diagonals
        _characterController.Move(movement * (moveSpeed * Time.deltaTime));

        ToolAction = ResolveAction();
    }

    private ToolAction ResolveAction()
    {
        if (!IsTooling) return ToolAction.None; // No action
        if (Mode == ToolMode.Magnet) return ToolAction.Magnet; // Magnet
        if (PlayerSensor.Instance.WaterTankController) // Water : over water tank
        {
            return PlayerWaterSystem.Instance.CanRechargeWater
                   && PlayerSensor.Instance.WaterTankController.IsWaterLevelInRange ? ToolAction.Recharge : ToolAction.None;
        } // Water : not water tank
        return PlayerWaterSystem.Instance.CanSpray ? ToolAction.Water : ToolAction.None;
    }
}