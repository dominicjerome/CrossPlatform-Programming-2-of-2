using Application = UnityEngine.Device.Application;
using UnityEngine;

// Hides things like the on-screen joystick on PC
public class MobileOnly : MonoBehaviour
{
    void Awake()
    {
        if (!Application.isMobilePlatform) gameObject.SetActive(false);
    }
}