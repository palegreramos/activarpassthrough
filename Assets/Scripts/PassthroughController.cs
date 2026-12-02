using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;

public class PassthroughController : MonoBehaviour
{
    [SerializeField] private OVRPassthroughLayer passthroughLayer;
    [SerializeField] private Camera cam;
    [SerializeField] private TMP_Text texto;
    [SerializeField] private TMP_Text textoModo;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (passthroughLayer == null)
        {
            passthroughLayer = Object.FindFirstObjectByType<OVRPassthroughLayer>();
        }

        if (cam == null)
        {
            cam = Camera.main;
        }

        if (texto == null)
        {
            texto = Object.FindFirstObjectByType<TextMeshProUGUI>();
        }

        if (textoModo == null)
        {
            textoModo = Object.FindFirstObjectByType<TextMeshPro>();
        }
    }

    public void Mover(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            Vector2 moveInput = ctx.ReadValue<Vector2>();
            if (DetectHand(ctx) == "LEFT")
            {
                texto.text = $"Move Input: {moveInput} from {DetectHand(ctx)}";
            }
        }
    }
    public void Grip(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;
        texto.text = $"Grip Button Pressed {DetectHand(ctx)}";
        TogglePassthrough();
    }
    public void Aumentar(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;
        texto.text = $"Primary Button Pressed {DetectHand(ctx)}";
        texto.fontSize++;
    }

    public void Disminuir(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            texto.text = $"Primary Button Pressed {DetectHand(ctx)}";
            texto.fontSize--;
        }
    }

    public void Trigger(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            texto.text = $"Trigger Button Pressed {DetectHand(ctx)}";
            TogglePassthrough();
        }
    }
    public void Secondary(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            texto.text = $"Secondary Button Pressed {DetectHand(ctx)}";
          
        }
    }
    // Detecta si es mano izquierda o derecha
    private string DetectHand(InputAction.CallbackContext ctx)
    {
        XRController controller = ctx.control.device as XRController;

        if (controller == null)
            return "UNKNOWN";
        
        if (controller == XRController.leftHand)
            return "LEFT";

        if (controller == XRController.rightHand)
            return "RIGHT";

        return "UNKNOWN";
    }

    public void TogglePassthrough()
    {
        if (passthroughLayer != null)
        {
            passthroughLayer.hidden = !passthroughLayer.hidden;
            ToggleBackground();
            textoModo.text = passthroughLayer.hidden
                     ? "Realidad virtual"
                     : "Realidad mixta";   
        }
    }
    public void ToggleBackground()
    {
        cam.clearFlags = passthroughLayer.hidden
            ? CameraClearFlags.Skybox
            : CameraClearFlags.SolidColor;
    }
}
