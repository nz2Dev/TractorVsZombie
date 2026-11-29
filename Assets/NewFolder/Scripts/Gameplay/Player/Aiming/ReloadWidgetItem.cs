using UnityEngine;
using UnityEngine.UI;

public class ReloadWidgetItem : MonoBehaviour {

    [SerializeField] private Image categoryIcon;
    [SerializeField] private Image reloadFill;

    public void SetState(Sprite bulletIcon, float progress) {
        categoryIcon.sprite = bulletIcon;
        reloadFill.fillAmount = Mathf.Clamp01(progress);
    }

}
