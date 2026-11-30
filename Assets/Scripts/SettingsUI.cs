using UnityEngine;
using UnityEngine.UI;

public class SettingsUI : UIWindow
{
    [SerializeField] private Slider _volumeSlider;

    public override void Initialize()
    {
        base.Initialize();
        if (_volumeSlider == null)
            return;

        _volumeSlider.SetValueWithoutNotify(AudioListener.volume);
        _volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
    }

    private static void OnVolumeChanged(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat("Runner.Volume", value);
        PlayerPrefs.Save();
    }
}
