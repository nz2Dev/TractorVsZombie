using TMPro;
using UnityEngine;

public class DrivingInputDisplay : MonoBehaviour {

    [SerializeField] private Canvas worldSpaceCanvas;
    [SerializeField] private TextMeshProUGUI forwardKey;
    [SerializeField] private TextMeshProUGUI leftKey;
    [SerializeField] private TextMeshProUGUI reverseKey;
    [SerializeField] private TextMeshProUGUI rightKey;
    [SerializeField] private TextMeshProUGUI orientationCaption;

    public void SetPose(Vector3 position, Vector3 forward) {
        transform.position = position;
        transform.rotation = Quaternion.LookRotation(forward, Vector3.up);
    }
}
