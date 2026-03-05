using UnityEngine;
using UnityEngine.UI;

public class volumemanager : MonoBehaviour
{

    private Slider slider;

    private void Start()
    {
        slider = GetComponent<Slider>();

        slider.value = AudioManager.Instance.GetVolume();

        slider.onValueChanged.AddListener(ChangeVolume);
    }

    void ChangeVolume(float value)
    {
        AudioManager.Instance.SetVolume(value);
    }

}
