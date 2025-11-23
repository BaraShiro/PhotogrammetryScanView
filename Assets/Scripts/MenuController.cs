using UnityEngine;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    [SerializeField] private Light mainLight;
    [SerializeField] private CameraController cameraController;
    [SerializeField] private GameObject panel;
    [SerializeField] private RectTransform buttonImageTransform;

    private bool menuVisible = true;

    public void SetSolarZenithAngle(Slider slider)
    {
        Vector3 rotation = mainLight.transform.localEulerAngles;
        rotation.x = slider.value;
        mainLight.transform.localEulerAngles = rotation;
    }

    public void SetSolarAzimuthAngle(Slider slider)
    {
        Vector3 rotation = mainLight.transform.localEulerAngles;
        rotation.y = slider.value;
        mainLight.transform.localEulerAngles = rotation;
    }

    public void SetLightIntensity(Slider slider)
    {
        mainLight.intensity = slider.value;
    }

    public void SetMovementSpeed(Slider slider)
    {
        cameraController.moveSpeed = slider.value;
    }

    public void SetMouseSensitivity(Slider slider)
    {
        cameraController.lookSensitivity = slider.value;
    }

    public void TogglePanel()
    {
        Vector3 rotation = buttonImageTransform.localEulerAngles;
        if (menuVisible)
        {
            rotation.z = 0;
            panel.SetActive(false);
        }
        else
        {
            rotation.z = 180;
            panel.gameObject.SetActive(true);
        }

        buttonImageTransform.localEulerAngles = rotation;
        menuVisible = !menuVisible;
    }
}
