using Godot;
using System;

public partial class SpaceShipVisual : Polygon2D
{
    [Export] private float maxShake = 0.25f;
    [Export] private float shakeIntensity = 10f;

    private RigidBody2D spaceShipRef;

    public override void _Ready()
    {
        spaceShipRef = GetParent<RigidBody2D>();
    }

    public override void _Process(double delta)
    {
        Vector2 currentVelocity = spaceShipRef.LinearVelocity;
        float targetRotation = (currentVelocity.X / 500f) * maxShake;
        Rotation = Mathf.Lerp(Rotation, targetRotation, (float)delta * shakeIntensity);
    }
}
