using UnityEngine;

public class VelocityMover2D : IMover2D
{
    private readonly Rigidbody2D _rb;

    public VelocityMover2D(Rigidbody2D rb)
    {
        _rb = rb;
    }

    public void Move(Vector2 direction, float speed)
    {
        _rb.linearVelocity = direction * speed;
    }
}