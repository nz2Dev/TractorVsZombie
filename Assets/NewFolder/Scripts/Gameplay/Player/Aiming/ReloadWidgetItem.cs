using UnityEngine;
using UnityEngine.UI;

public class ReloadWidgetItem : MonoBehaviour {

    [SerializeField] private Image categoryIcon;
    [SerializeField] private Image reloadFill;

    public void SetState(Sprite bulletIcon, float progress) {
        categoryIcon.sprite = bulletIcon;
        reloadFill.fillAmount = Mathf.Clamp01(progress);
    }

    public Vector3 GetDirectionInParentSpace(Transform parent, Vector2 direction) {
        var localDirection = new Vector3(direction.x, direction.y, 0f);
        var worldDirection = categoryIcon.rectTransform.TransformDirection(localDirection);
        return parent.InverseTransformDirection(worldDirection);
    }

}
