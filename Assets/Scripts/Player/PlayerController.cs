using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    private IMover2D _mover;
    [SerializeField] private float moveSpeed = 5f;

    void Awake()
    {
        _mover = new VelocityMover2D(GetComponent<Rigidbody2D>());
    }

    void Update()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        Vector2 direction = new Vector2(moveX, moveY).normalized;

        _mover.Move(direction, moveSpeed);
    }
}