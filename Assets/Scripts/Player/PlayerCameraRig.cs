using UnityEngine;

public sealed class PlayerCameraRig : MonoBehaviour
{
    [SerializeField] private Vector3 offset = new Vector3(0f, 3f, -6f);
    [SerializeField] private float sensitivity = 2f;

    private Transform target;
    private float yaw;
    private float pitch = 15f;

    public void Configure(Transform target)
    {
        this.target = target;
    }

    private void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        float lookHorizontal = Input.GetAxis("Mouse X") + Input.GetAxis("GamepadLookHorizontal") * 2.5f;
        float lookVertical = Input.GetAxis("Mouse Y") + Input.GetAxis("GamepadLookVertical") * 2.5f;
        yaw += lookHorizontal * sensitivity;
        pitch = Mathf.Clamp(pitch - lookVertical * sensitivity, -20f, 70f);
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        transform.position = target.position + rotation * offset;
        transform.rotation = rotation;
    }
}
