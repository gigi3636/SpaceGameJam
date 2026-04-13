using Godot;
using System;

public partial class Obstacle : RigidBody2D
{
    public override void _Ready()
    {
        ContactMonitor = true;
        MaxContactsReported = 1;

        BodyEntered += OnBodyEntered;
    }

    private void OnBodyEntered(Node body)
    {

        if (body is SpaceShip pIntruder)
        {
            pIntruder.Hit(Mass);
        }
    }

    public override void _ExitTree()
    {
        BodyEntered -= OnBodyEntered;
    }
}
