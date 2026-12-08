using System.Collections.Generic;
using UnityEngine;

// Central input shim for PS Vita.
//
// Gameplay code was written for keyboard/mouse. Rather than editing hundreds
// of call sites with platform #ifs, every UnityEngine.Input call is routed
// through this class, which translates desktop controls to Vita buttons and
// sticks. Touch/front-panel APIs are forwarded unchanged.
public static class VitaInput
{
    private const KeyCode Cross = KeyCode.JoystickButton0;
    private const KeyCode Circle = KeyCode.JoystickButton1;
    private const KeyCode Square = KeyCode.JoystickButton2;
    private const KeyCode Triangle = KeyCode.JoystickButton3;
    private const KeyCode L = KeyCode.JoystickButton4;
    private const KeyCode R = KeyCode.JoystickButton5;
    private const KeyCode Select = KeyCode.JoystickButton6;
    private const KeyCode Start = KeyCode.JoystickButton7;
    private const KeyCode DpadUp = KeyCode.JoystickButton8;
    private const KeyCode DpadRight = KeyCode.JoystickButton9;
    private const KeyCode DpadDown = KeyCode.JoystickButton10;
    private const KeyCode DpadLeft = KeyCode.JoystickButton11;

    private static readonly KeyCode[] VirtualKeys = new KeyCode[]
    {
        KeyCode.A, KeyCode.D, KeyCode.W, KeyCode.S,
        KeyCode.LeftArrow, KeyCode.RightArrow, KeyCode.UpArrow, KeyCode.DownArrow
    };

    private static int virtualFrame = -1;
    private static readonly Dictionary<KeyCode, bool> virtualCurrent = new Dictionary<KeyCode, bool>();
    private static readonly Dictionary<KeyCode, bool> virtualPrevious = new Dictionary<KeyCode, bool>();

    // PS Vita has no desktop mouse. Menu code still expects a screen-space cursor,
    // so keep a virtual one driven by the right stick/D-pad and overridden by touch.
    private static int virtualMouseFrame = -1;
    private static Vector3 virtualMousePosition = Vector3.zero;
    private static bool virtualMouseReady;
    private static bool virtualMouseDown;
    private static bool virtualMouseUp;
    private static bool virtualMouseHeld;
    private static bool cursorMovementSuppressed;
    private static bool menuClickPending;
    private static float menuClickTime;

    // IMGUI Repaint can run on a different frame from the Update that sampled
    // Cross. Keep a short-lived menu-only latch so VitaClickRect cannot miss it.
    private const float MenuClickLifetime = 0.5f;

    public static Vector3 acceleration
    {
        get { return UnityEngine.Input.acceleration; }
    }

    public static bool anyKeyDown
    {
        get
        {
            if (UnityEngine.Input.anyKeyDown)
            {
                return true;
            }

            KeyCode[] buttons = new KeyCode[] { Cross, Circle, Square, Triangle, L, R, Select, Start, DpadUp, DpadRight, DpadDown, DpadLeft };
            for (int i = 0; i < buttons.Length; i++)
            {
                if (UnityEngine.Input.GetKeyDown(buttons[i]))
                {
                    return true;
                }
            }

            return false;
        }
    }

    public static string inputString
    {
        get { return UnityEngine.Input.inputString; }
    }

    public static Vector3 mousePosition
    {
        get
        {
            if (Application.platform != RuntimePlatform.PSP2)
            {
                return UnityEngine.Input.mousePosition;
            }
            UpdateVirtualMouse();
            return virtualMousePosition;
        }
    }

    public static Touch[] touches
    {
        get { return UnityEngine.Input.touches; }
    }

    public static int touchCount
    {
        get { return UnityEngine.Input.touchCount; }
    }

    public static void ResetInputAxes()
    {
        UnityEngine.Input.ResetInputAxes();
    }

    public static Touch GetTouch(int index)
    {
        return UnityEngine.Input.GetTouch(index);
    }

    public static float GetAxis(string axisName)
    {
        if (axisName == "Mouse X")
        {
            return UnityEngine.Input.GetAxis("VitaRightX");
        }
        if (axisName == "Mouse Y")
        {
            return UnityEngine.Input.GetAxis("VitaRightY");
        }
        if (axisName == "Mouse ScrollWheel")
        {
            return (UnityEngine.Input.GetKey(R) ? 1f : 0f) - (UnityEngine.Input.GetKey(L) ? 1f : 0f);
        }
        if (axisName == "Horizontal")
        {
            return Mathf.Clamp(UnityEngine.Input.GetAxis(axisName) + DpadHorizontal(), -1f, 1f);
        }
        if (axisName == "Vertical")
        {
            return Mathf.Clamp(UnityEngine.Input.GetAxis(axisName) + DpadVertical(), -1f, 1f);
        }
        if (axisName == "Jump")
        {
            return Mathf.Clamp01(UnityEngine.Input.GetAxis("Jump") + (UnityEngine.Input.GetKey(Triangle) ? 1f : 0f));
        }
        if (axisName == "Fire1")
        {
            return UnityEngine.Input.GetKey(Cross) ? 1f : UnityEngine.Input.GetAxis(axisName);
        }
        if (axisName == "Fire2")
        {
            return UnityEngine.Input.GetKey(Circle) ? 1f : UnityEngine.Input.GetAxis(axisName);
        }
        if (axisName == "Fire3")
        {
            return UnityEngine.Input.GetKey(Square) ? 1f : UnityEngine.Input.GetAxis(axisName);
        }
        return UnityEngine.Input.GetAxis(axisName);
    }

    public static float GetAxisRaw(string axisName)
    {
        if (axisName == "Mouse X")
        {
            return UnityEngine.Input.GetAxisRaw("VitaRightX");
        }
        if (axisName == "Mouse Y")
        {
            return UnityEngine.Input.GetAxisRaw("VitaRightY");
        }
        if (axisName == "Mouse ScrollWheel")
        {
            return (UnityEngine.Input.GetKey(R) ? 1f : 0f) - (UnityEngine.Input.GetKey(L) ? 1f : 0f);
        }
        if (axisName == "Horizontal")
        {
            return Mathf.Clamp(UnityEngine.Input.GetAxisRaw(axisName) + DpadHorizontal(), -1f, 1f);
        }
        if (axisName == "Vertical")
        {
            return Mathf.Clamp(UnityEngine.Input.GetAxisRaw(axisName) + DpadVertical(), -1f, 1f);
        }
        return UnityEngine.Input.GetAxisRaw(axisName);
    }

    public static bool GetButton(string buttonName)
    {
        KeyCode key = MapButton(buttonName);
        if (key != KeyCode.None)
        {
            return GetKey(key);
        }
        return UnityEngine.Input.GetButton(buttonName);
    }

    public static bool GetButtonDown(string buttonName)
    {
        KeyCode key = MapButton(buttonName);
        if (key != KeyCode.None)
        {
            return GetKeyDown(key);
        }
        return UnityEngine.Input.GetButtonDown(buttonName);
    }

    public static bool GetButtonUp(string buttonName)
    {
        KeyCode key = MapButton(buttonName);
        if (key != KeyCode.None)
        {
            return GetKeyUp(key);
        }
        return UnityEngine.Input.GetButtonUp(buttonName);
    }

    public static bool GetKey(KeyCode key)
    {
        if (IsVirtualKey(key))
        {
            RefreshVirtualKeys();
            return virtualCurrent[key];
        }

        return UnityEngine.Input.GetKey(MapKey(key));
    }

    public static bool GetKeyDown(KeyCode key)
    {
        if (IsVirtualKey(key))
        {
            RefreshVirtualKeys();
            return virtualCurrent[key] && !virtualPrevious[key];
        }

        return UnityEngine.Input.GetKeyDown(MapKey(key));
    }

    public static bool GetKeyUp(KeyCode key)
    {
        if (IsVirtualKey(key))
        {
            RefreshVirtualKeys();
            return !virtualCurrent[key] && virtualPrevious[key];
        }

        return UnityEngine.Input.GetKeyUp(MapKey(key));
    }

    public static bool GetMouseButton(int button)
    {
        if (Application.platform != RuntimePlatform.PSP2)
        {
            return UnityEngine.Input.GetMouseButton(button);
        }
        if (button == 0)
        {
            UpdateVirtualMouse();
            return virtualMouseHeld;
        }
        return GetKey(MapMouseButton(button));
    }

    public static bool GetMouseButtonDown(int button)
    {
        if (Application.platform != RuntimePlatform.PSP2)
        {
            return UnityEngine.Input.GetMouseButtonDown(button);
        }
        if (button == 0)
        {
            UpdateVirtualMouse();
            return virtualMouseDown;
        }
        return GetKeyDown(MapMouseButton(button));
    }

    public static bool GetMouseButtonUp(int button)
    {
        if (Application.platform != RuntimePlatform.PSP2)
        {
            return UnityEngine.Input.GetMouseButtonUp(button);
        }
        if (button == 0)
        {
            UpdateVirtualMouse();
            return virtualMouseUp;
        }
        return GetKeyUp(MapMouseButton(button));
    }

    public static void SetVirtualMousePosition(Vector2 position)
    {
        virtualMousePosition = new Vector3(position.x, position.y, 0f);
        virtualMouseReady = true;
    }

    // While an IMGUI window has focus-based navigation, sticks move the selection
    // instead of the raw cursor. This stops the cursor drifting off the selected
    // control between OnGUI and the next click.
    public static void SetCursorMovementSuppressed(bool suppressed)
    {
        cursorMovementSuppressed = suppressed;
    }

    // Called once per frame by VitaMenuCursor, and lazily by input readers so
    // Button.Update and OnGUI always observe the same frame's cursor/click state.
    public static void UpdateVirtualMouse()
    {
        if (virtualMouseFrame == Time.frameCount)
        {
            return;
        }
        virtualMouseFrame = Time.frameCount;

        if (Application.platform != RuntimePlatform.PSP2)
        {
            virtualMouseDown = false;
            virtualMouseUp = false;
            virtualMouseHeld = false;
            return;
        }

        if (!virtualMouseReady)
        {
            virtualMousePosition = new Vector3(Screen.width * 0.5f, Screen.height * 0.5f, 0f);
            virtualMouseReady = true;
        }

        float moveX = UnityEngine.Input.GetAxisRaw("VitaRightX");
        float moveY = UnityEngine.Input.GetAxisRaw("VitaRightY");
        if (Mathf.Abs(moveX) < 0.2f && Mathf.Abs(moveY) < 0.2f)
        {
            moveX = UnityEngine.Input.GetAxisRaw("VitaDpadX");
            moveY = UnityEngine.Input.GetAxisRaw("VitaDpadY");
        }
        if (Mathf.Abs(moveX) < 0.2f && Mathf.Abs(moveY) < 0.2f)
        {
            moveX = GetAxisRaw("Horizontal");
            moveY = GetAxisRaw("Vertical");
        }
        if (cursorMovementSuppressed)
        {
            moveX = 0f;
            moveY = 0f;
        }

        float speed = 460f * Time.unscaledDeltaTime;
        virtualMousePosition.x = Mathf.Clamp(virtualMousePosition.x + moveX * speed, 0f, Screen.width);
        virtualMousePosition.y = Mathf.Clamp(virtualMousePosition.y - moveY * speed, 0f, Screen.height);

        bool touchDown = false;
        bool touchUp = false;
        bool touchHeld = UnityEngine.Input.touchCount > 0;
        for (int i = 0; i < UnityEngine.Input.touchCount; i++)
        {
            Touch touch = UnityEngine.Input.GetTouch(i);
            if (touch.phase == TouchPhase.Began)
            {
                virtualMousePosition.x = touch.position.x;
                virtualMousePosition.y = touch.position.y;
                touchDown = true;
            }
            if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
            {
                touchUp = true;
            }
        }

        virtualMouseHeld = UnityEngine.Input.GetKey(Cross) || touchHeld;
        bool crossDown = UnityEngine.Input.GetKeyDown(Cross) || touchDown;
        virtualMouseDown = crossDown;
        virtualMouseUp = UnityEngine.Input.GetKeyUp(Cross) || touchUp;

        if (crossDown)
        {
            menuClickPending = true;
            menuClickTime = Time.unscaledTime;
        }
        if (menuClickPending && Time.unscaledTime - menuClickTime > MenuClickLifetime)
        {
            menuClickPending = false;
        }
    }

    public static bool HasMenuClick()
    {
        UpdateVirtualMouse();
        return menuClickPending;
    }

    public static bool ConsumeMenuClick()
    {
        if (!HasMenuClick()) return false;
        menuClickPending = false;
        return true;
    }

    public static void ClearMenuClick()
    {
        menuClickPending = false;
    }

    private static KeyCode MapMouseButton(int button)
    {
        if (button == 0) { return Cross; }
        if (button == 1) { return Circle; }
        if (button == 2) { return Square; }
        if (button == 3) { return Triangle; }
        return KeyCode.None;
    }

    private static KeyCode MapButton(string buttonName)
    {
        if (buttonName == "Fire1" || buttonName == "Submit") { return Cross; }
        if (buttonName == "Fire2" || buttonName == "Cancel") { return Circle; }
        if (buttonName == "Fire3") { return Square; }
        if (buttonName == "Jump") { return Triangle; }
        return KeyCode.None;
    }

    private static KeyCode MapKey(KeyCode key)
    {
        // Desktop keyboard codes are real keys. Vita translation must only apply
        // to the PSP2 player; otherwise WASD/arrows/Shift/Space are swallowed.
        if (Application.platform != RuntimePlatform.PSP2)
        {
            return key;
        }

        switch (key)
        {
            case KeyCode.Escape:
            case KeyCode.Pause:
            case KeyCode.M:
            case KeyCode.H:
            case KeyCode.B:
                return Start;

            case KeyCode.Return:
            case KeyCode.KeypadEnter:
            case KeyCode.C:
            case KeyCode.Mouse0:
                return Cross;

            case KeyCode.Space:
            case KeyCode.Mouse3:
            case KeyCode.E:
                return Triangle;

            case KeyCode.Mouse1:
            case KeyCode.R:
                return Circle;

            case KeyCode.Mouse2:
            case KeyCode.F:
                return Square;

            case KeyCode.LeftShift:
            case KeyCode.RightShift:
            case KeyCode.LeftControl:
            case KeyCode.RightControl:
            case KeyCode.LeftAlt:
            case KeyCode.RightAlt:
            case KeyCode.I:
            case KeyCode.V:
            case KeyCode.Alpha1:
            case KeyCode.Alpha2:
                return L;

            case KeyCode.Tab:
                // Scoreboard is D-pad down in-race (Game.cs); R is the machine gun.
                return KeyCode.None;

            case KeyCode.PageUp:
            case KeyCode.T:
            case KeyCode.Alpha3:
            case KeyCode.Alpha4:
                return R;

            case KeyCode.PageDown:
            case KeyCode.Backspace:
            case KeyCode.N:
            case KeyCode.Alpha5:
                return Select;

            case KeyCode.F1: return L;
            case KeyCode.F2: return R;
            case KeyCode.F3: return Select;
            case KeyCode.F4: return Start;
            case KeyCode.F5: return Cross;
            case KeyCode.F6: return Circle;
            case KeyCode.F7: return Square;
            case KeyCode.F8: return Triangle;
            default:
                return key;
        }
    }

    private static bool IsVirtualKey(KeyCode key)
    {
        // Desktop keyboard codes are real keys. The virtual route exists only
        // to translate those codes onto Vita sticks/buttons.
        if (Application.platform != RuntimePlatform.PSP2)
        {
            return false;
        }

        for (int i = 0; i < VirtualKeys.Length; i++)
        {
            if (VirtualKeys[i] == key)
            {
                return true;
            }
        }
        return false;
    }

    private static int dpadFrame = -1;
    private static bool dpadUpNow, dpadUpPrev, dpadDownNow, dpadDownPrev;

    private static void RefreshDpad()
    {
        if (dpadFrame == Time.frameCount) return;
        dpadFrame = Time.frameCount;
        dpadUpPrev = dpadUpNow;
        dpadDownPrev = dpadDownNow;
        float y = DpadVertical();
        dpadUpNow = y > 0.5f || UnityEngine.Input.GetKey(DpadUp);
        dpadDownNow = y < -0.5f || UnityEngine.Input.GetKey(DpadDown);
    }

    // In-race D-pad up: cycle camera.
    public static bool DpadUpPressed()
    {
        RefreshDpad();
        return dpadUpNow && !dpadUpPrev;
    }

    // In-race D-pad down: scoreboard.
    public static bool DpadDownPressed()
    {
        RefreshDpad();
        return dpadDownNow && !dpadDownPrev;
    }

    private static float DpadHorizontal()
    {
        return UnityEngine.Input.GetAxisRaw("VitaDpadX");
    }

    private static float DpadVertical()
    {
        return UnityEngine.Input.GetAxisRaw("VitaDpadY");
    }

    private static void RefreshVirtualKeys()
    {
        if (virtualFrame == Time.frameCount)
        {
            return;
        }

        virtualFrame = Time.frameCount;
        // Read the left stick through dedicated axes so the duplicate Horizontal
        // and Vertical definitions in InputManager.asset cannot make steering
        // ambiguous. D-pad remains a fallback.
        float horizontal = Mathf.Clamp(UnityEngine.Input.GetAxisRaw("VitaLeftX") + DpadHorizontal(), -1f, 1f);
        // D-pad up/down are camera/scoreboard in-race, so throttle only reads the stick
        // (plus Cross/Square below).
        float vertical = Mathf.Clamp(UnityEngine.Input.GetAxisRaw("VitaLeftY"), -1f, 1f);

        for (int i = 0; i < VirtualKeys.Length; i++)
        {
            KeyCode key = VirtualKeys[i];
            bool previous;
            virtualCurrent.TryGetValue(key, out previous);
            virtualPrevious[key] = previous;

            bool current;
            if (key == KeyCode.A || key == KeyCode.LeftArrow)
            {
                current = horizontal < -0.4f;
            }
            else if (key == KeyCode.D || key == KeyCode.RightArrow)
            {
                current = horizontal > 0.4f;
            }
            else if (key == KeyCode.W || key == KeyCode.UpArrow)
            {
                // Cross is the primary accelerator; left stick up is a fallback.
                current = vertical > 0.4f || UnityEngine.Input.GetKey(Cross);
            }
            else
            {
                // Square is the primary brake/reverse; left stick down is a fallback.
                current = vertical < -0.4f || UnityEngine.Input.GetKey(Square);
            }

            virtualCurrent[key] = current;
        }
    }
}
