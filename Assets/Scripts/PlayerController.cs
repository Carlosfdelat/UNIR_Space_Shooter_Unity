using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float speed = 5f;

    private Camera mainCamera;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        mainCamera = Camera.main;
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    void Update()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard == null)
            return;

        Vector2 direction = Vector2.zero;

        if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed)
            direction.y += 1;

        if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed)
            direction.y -= 1;

        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
            direction.x -= 1;

        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
            direction.x += 1;

        direction = direction.normalized;

        transform.position +=
            (Vector3)direction * speed * Time.deltaTime;

        LimitMovement();
    }

    void LimitMovement()
    {
        float halfHeight = mainCamera.orthographicSize;
        float halfWidth = halfHeight * mainCamera.aspect;

        Vector3 center = mainCamera.transform.position;
        Vector3 position = transform.position;
        Vector3 margin = spriteRenderer.bounds.extents;

        position.x = Mathf.Clamp(
            position.x,
            center.x - halfWidth + margin.x,
            center.x + halfWidth - margin.x
        );

        position.y = Mathf.Clamp(
            position.y,
            center.y - halfHeight + margin.y,
            center.y + halfHeight - margin.y
        );

        transform.position = position;
    }
}
