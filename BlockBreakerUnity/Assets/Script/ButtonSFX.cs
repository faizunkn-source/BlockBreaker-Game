using UnityEngine;

public class ButtonSFX : MonoBehaviour
{
    public void ClickSound()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayButtonClick();
        }
    }
}