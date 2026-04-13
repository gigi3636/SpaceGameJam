using Godot;
using System;

public partial class Iss : StaticBody2D
{

    public int IssMass = 100;
    private void _on_colision_area_body_entered(Node body)
    {

        if (body is SpaceShip pIntruder)
        {
            pIntruder.Hit(IssMass);
        }
    }

    private void _on_refuel_area_body_entered(Node body)
    {
        if (body is SpaceShip pIntruder)
        {
            pIntruder.AboardIss();

        }
    }



}
