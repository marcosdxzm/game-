using UnityEngine;

public sealed class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float rotationSpeed = 12f;
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private PlayerCharacterAdapter characterAdapter;

    private IPlayerCharacterAdapter adapter;

    public void Configure(IPlayerCharacterAdapter characterAdapter, Transform camera)
    {
        adapter = characterAdapter;
        cameraTransform = camera;
    }

    public void SetCamera(Transform camera)
    {
        cameraTransform = camera;
    }

    private void Awake()
    {
        if (characterAdapter != null)
        {
            adapter = characterAdapter;
        }
        else
        {
            adapter = GetComponentInChildren<PlayerCharacterAdapter>();
        }
    }

    private void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal") + Input.GetAxisRaw("GamepadHorizontal");
        float vertical = Input.GetAxisRaw("Vertical") + Input.GetAxisRaw("GamepadVertical");
        Vector3 input = new Vector3(horizontal, 0f, vertical);
        if (input.sqrMagnitude > 1f)
        {
            input.Normalize();
        }

        Vector3 forward = cameraTransform != null ? cameraTransform.forward : Vector3.forward;
        Vector3 right = cameraTransform != null ? cameraTransform.right : Vector3.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();
        Vector3 direction = forward * input.z + right * input.x;

        transform.position += direction * moveSpeed * Time.deltaTime;
        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        adapter?.SetLocomotion(direction.magnitude);
    }
}
