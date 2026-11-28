using System;

using UnityEngine;
using UnityEngine.UI;

public class TruckStatsDisplay : MonoBehaviour {
    
    [SerializeField] private CanvasRig canvasRig;
    [SerializeField] private HealthWidget healthWidget;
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

    public void ShowHealthBar(int health, int maxHealth) {
        healthWidget.gameObject.SetActive(true);
        healthWidget.SetBar(health, maxHealth);
    }

    public void HideHealthBar() {
        healthWidget.gameObject.SetActive(false);
    }

}
