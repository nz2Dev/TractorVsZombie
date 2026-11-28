using System;

using TMPro;

using UnityEngine;
using UnityEngine.UI;

public class PlatformStatsDisplay : MonoBehaviour {

    [SerializeField] private CanvasRig canvasRig;
    [SerializeField] private GameObject loadoutDisplayContainer;  
    [SerializeField] private HealthWidget healthWidget;
    [SerializeField] private TextMeshProUGUI durabilityLabel;
    [SerializeField] private Image bulletImage;
    [SerializeField] private Image selectionUnderline;
    [SerializeField] private Color defaultUnderlineColor;
    [SerializeField] private Color activatedUnderlineColor;

    public Vector3 WorldPosition {
        set {
            transform.position = value;
        }
    }

    public Transform AimTransform {
        set {
            canvasRig.AimTransform = value;
        }
    }

    public Vector3 ForwardInput {
        set {
            canvasRig.ForwardInput = value;
        }
    }

    public Sprite BulletIcon {
        set {
            bulletImage.sprite = value;
        }
    }

    public bool LoadoutDisplayed {
        set {
            loadoutDisplayContainer.SetActive(value);
        }
    }

    internal void ShowSelectionHighlight(bool show) {
        selectionUnderline.gameObject.SetActive(show);
        selectionUnderline.color = defaultUnderlineColor;
        bulletImage.color = defaultUnderlineColor;
    }

    internal void ShowSelectionHighlightActivated() {
        selectionUnderline.gameObject.SetActive(true);
        selectionUnderline.color = activatedUnderlineColor;
        bulletImage.color = activatedUnderlineColor;
    }

    public void SetHealthBar(int health, int maxHealth) {
        healthWidget.gameObject.SetActive(true);
        healthWidget.SetBar(health, maxHealth);
    }

    internal void SetDurabilityBar(int durability, int maxDurability) {
        durabilityLabel.text = $"[{durability} out of {maxDurability}]";
    }
}
