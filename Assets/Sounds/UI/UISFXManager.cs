
#nullable enable

using UnityEngine;
using UnityEngine.UI;

public enum MenuUISFX
{
    MenuUIButton,
    MenuUIButtonDeny,
    MenuUIButtonReturn,
    MenuUIButtonError,
    PlayerInputActionOpen,
    PlayerInputActionClose
}

[RequireComponent(typeof(AudioSource))]
public class UISFXManager : MonoBehaviour
{
    public AudioClip? menuUIButtonSFX;
    public AudioClip? menuUIButtonErrorSFX;
    public AudioClip? playerInputActionOpenSFX;
    public AudioClip? playerInputActionCloseSFX;

    private AudioSource? uiSFXAudioSource;

    private void Start()
    {
        uiSFXAudioSource = GetComponent<AudioSource>();

        Button[] foundUIInteractables =
            FindObjectsByType<Button>(FindObjectsInactive.Include);

        Toggle[] foundUIToggles =
            FindObjectsByType<Toggle>(FindObjectsInactive.Include);

        foreach (Button uiInteractable in foundUIInteractables)
        {
            if (uiInteractable.gameObject.CompareTag("MenuUIButton"))
            {
                uiInteractable.onClick.AddListener(() =>
                    PlayUISFX(MenuUISFX.MenuUIButton));
            }
            else if (uiInteractable.gameObject.CompareTag("MenuUIButtonDeny"))
            {
                uiInteractable.onClick.AddListener(() =>
                    PlayUISFX(MenuUISFX.MenuUIButtonDeny));
            }
            else if (uiInteractable.gameObject.CompareTag("MenuUIButtonReturn"))
            {
                uiInteractable.onClick.AddListener(() =>
                    PlayUISFX(MenuUISFX.MenuUIButtonReturn));
            }
            else if (uiInteractable.gameObject.CompareTag("MenuUIButtonError"))
            {
                uiInteractable.onClick.AddListener(() =>
                    PlayUISFX(MenuUISFX.MenuUIButtonError));
            }
        }

        foreach (Toggle uiToggle in foundUIToggles)
        {
            if (uiToggle.gameObject.CompareTag("MenuUIToggle"))
            {
                uiToggle.onValueChanged.AddListener((bool val) =>
                {
                    if (val)
                    {
                        PlayUISFX(MenuUISFX.MenuUIButton);
                    }
                    else
                    {
                        PlayUISFX(MenuUISFX.MenuUIButtonReturn);
                    }
                });
            }
        }
    }

    public void PlayUISFX(MenuUISFX sfxType)
    {
        if (uiSFXAudioSource == null)
        {
            return;
        }

        AudioClip? selectedClip = null;

        switch (sfxType)
        {
            case MenuUISFX.PlayerInputActionOpen:
                selectedClip = playerInputActionOpenSFX;
                break;

            case MenuUISFX.PlayerInputActionClose:
                selectedClip = playerInputActionCloseSFX;
                break;

            case MenuUISFX.MenuUIButton:
                selectedClip = menuUIButtonSFX;
                break;

            case MenuUISFX.MenuUIButtonReturn:
            case MenuUISFX.MenuUIButtonDeny:
            case MenuUISFX.MenuUIButtonError:
                selectedClip = menuUIButtonErrorSFX;
                break;
        }

        if (selectedClip == null)
        {
            return;
        }

        uiSFXAudioSource.clip = selectedClip;
        uiSFXAudioSource.pitch = Random.Range(0.98f, 1.02f);
        uiSFXAudioSource.Play();
    }
}
