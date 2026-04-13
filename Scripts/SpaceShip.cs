using Godot;
using System;

public partial class SpaceShip : RigidBody2D
{
    [Export] private float propulsionForce = 200f;

    [Export] private Marker2D upLeftPropulsor;
    [Export] private Marker2D upRightPropulsor;
    [Export] private Marker2D downLeftPropulsor;
    [Export] private Marker2D downRightPropulsor;

    private bool isStabilizing;

    private float timePassed;
    private float percentOfStabilizing;
    private float rotationSpeed = 1f;
    private Vector2 currentVelocity;

    private const float MAX_FUEL = 100;
    private float currentFuel;

    private const int MAX_INTEGRITY = 1000;
    private float currentIntegrity;


    private const float DAMAGE_MULTIPLIER = 0.3f;


    private const float SCRAPE_DAMAGE_MULTIPLIER = 2.0f;

    public override void _Ready()
    {
        RefuelTank();
        RepairSpaceship();

        ContactMonitor = true;
        MaxContactsReported = 5;

        BodyEntered += OnBodyEntered;
    }

    public override void _PhysicsProcess(double delta)
    {
        ScrapingDamage((float)delta);

        if (Input.IsActionPressed("Down_Left"))
        {
            ApplyForce(downLeftPropulsor.Position, Vector2.Up * 1.5f);
            currentFuel -= 0.005f;

        }

        if (Input.IsActionPressed("Down_Right"))
        {
            ApplyForce(downRightPropulsor.Position, Vector2.Right);
        }

        if (Input.IsActionPressed("Up_Left"))
        {
            ApplyForce(upLeftPropulsor.Position, Vector2.Left);
        }

        if (Input.IsActionPressed("Up_Right"))
        {
            ApplyForce(upRightPropulsor.Position, Vector2.Down);
        }


        if (Input.IsActionPressed("Stabilize")) isStabilizing = true;
        else isStabilizing = false;

        float rotationDirection = 0f;

        if (Input.IsActionPressed("Rotate_Right"))
        {
            rotationDirection += 1f;
        }

        if (Input.IsActionPressed("Rotate_Left"))
        {
            rotationDirection -= 1f;
        }

        AngularVelocity = rotationDirection * rotationSpeed;
    }
    private void RefuelTank()
    {
        currentFuel = MAX_FUEL;
    }

    private void RepairSpaceship()
    {
        currentIntegrity = MAX_INTEGRITY;
    }

    public void Hit(float pCollisionMass)
    {
        float lSpeed = currentVelocity.Length();
        float lDamage = (pCollisionMass * lSpeed) * DAMAGE_MULTIPLIER;

        currentIntegrity -= lDamage;

        GD.Print($"Choc ! Vitesse: {lSpeed:F1} | Masse adverse: {pCollisionMass} | Degats subis: {lDamage:F1} | PV restants: {currentIntegrity:F1}");
        GD.Print($"Choc ! Vitesse: {lSpeed:F1} | Masse adverse: {pCollisionMass} | Degats subis: {lDamage:F1} | PV restants: {currentIntegrity:F1}");
        GD.Print($"Choc ! Vitesse: {lSpeed:F1} | Masse adverse: {pCollisionMass} | Degats subis: {lDamage:F1} | PV restants: {currentIntegrity:F1}");
        GD.Print($"Choc ! Vitesse: {lSpeed:F1} | Masse adverse: {pCollisionMass} | Degats subis: {lDamage:F1} | PV restants: {currentIntegrity:F1}");
        GD.Print($"Choc ! Vitesse: {lSpeed:F1} | Masse adverse: {pCollisionMass} | Degats subis: {lDamage:F1} | PV restants: {currentIntegrity:F1}");
        GD.Print($"Choc ! Vitesse: {lSpeed:F1} | Masse adverse: {pCollisionMass} | Degats subis: {lDamage:F1} | PV restants: {currentIntegrity:F1}");
        GD.Print($"Choc ! Vitesse: {lSpeed:F1} | Masse adverse: {pCollisionMass} | Degats subis: {lDamage:F1} | PV restants: {currentIntegrity:F1}");
        GD.Print($"Choc ! Vitesse: {lSpeed:F1} | Masse adverse: {pCollisionMass} | Degats subis: {lDamage:F1} | PV restants: {currentIntegrity:F1}");
        GD.Print($"Choc ! Vitesse: {lSpeed:F1} | Masse adverse: {pCollisionMass} | Degats subis: {lDamage:F1} | PV restants: {currentIntegrity:F1}");
        GD.Print($"Choc ! Vitesse: {lSpeed:F1} | Masse adverse: {pCollisionMass} | Degats subis: {lDamage:F1} | PV restants: {currentIntegrity:F1}");

        if (currentIntegrity <= 0)
        {
            DestroyShip();
        }
    }

    private void OnBodyEntered(Node body)
    {
        if (body is RigidBody2D otherRb)
        {
            float lSpeed = currentVelocity.Length();
            float impactDamage = (otherRb.Mass * lSpeed) * DAMAGE_MULTIPLIER;

            GD.Print($"[CHOC] Vitesse: {lSpeed:F1} | Masse: {otherRb.Mass} | Degats: {impactDamage:F1}| PV restants: {currentIntegrity:F1}");
            ApplyDamage(impactDamage);
        }
    }

    private void ScrapingDamage(float delta)
    {
        var contacts = GetCollidingBodies();

        foreach (Node body in contacts)
        {
            if (body is RigidBody2D otherRb)
            {
                float scrapeDamage = otherRb.Mass * SCRAPE_DAMAGE_MULTIPLIER * delta;

                ApplyDamage(scrapeDamage);

            }
            else if (body is Iss pIss)
            {
                float scrapeDamage = 1 * SCRAPE_DAMAGE_MULTIPLIER * delta;

                ApplyDamage(scrapeDamage);

            }
        }
    }

    private void ApplyDamage(float pDamage)
    {
        currentIntegrity -= pDamage;
        GD.Print($"[FROTTEMENT] Degats: {pDamage:F1}| PV restants: {currentIntegrity:F1}");
        if (currentIntegrity <= 0)
        {
            DestroyShip();
        }
    }

    private void DestroyShip()
    {

    }




    public override void _IntegrateForces(PhysicsDirectBodyState2D state)
    {

        if (isStabilizing)
        {
            if (currentVelocity == Vector2.Zero) return;
            if (percentOfStabilizing >= 1)
            {
                isStabilizing = false;
                return;
            }

            currentFuel -= 0.01f;
            GD.Print($"[STABILISATION]  Fuel restant: {currentFuel:F1}| ");



            timePassed += state.Step;

            percentOfStabilizing = (timePassed / ((Mathf.Abs(currentVelocity.X) + Mathf.Abs(currentVelocity.Y)) / 90));


            state.LinearVelocity = new Vector2(Mathf.Lerp(currentVelocity.X, 0, percentOfStabilizing), Mathf.Lerp(currentVelocity.Y, 0, percentOfStabilizing));



            //state.LinearVelocity = Vector2.Zero;
            state.AngularVelocity = 0.0f;

        }
        else
        {
            currentVelocity = state.LinearVelocity;
            timePassed = 0;
            percentOfStabilizing = 0;


        }


    }

    private void FuelTankEmpty()
    {
        GD.Print("No fuel");
    }

    public void AboardIss()
    {
        RepairSpaceship();
        RefuelTank();
        GD.Print($"[REPARATION] | PV : {currentIntegrity:F1} | Fuel : {currentFuel:F1}|");

    }

    private void ApplyForce(Vector2 lLocalPosition, Vector2 lLocalDirection)
    {
        if (currentFuel <= 0)
        {
            FuelTankEmpty();
            return;
        }

        currentFuel -= 0.01f;
        GD.Print($"[ACCELERATION]  Fuel restant: {currentFuel:F1}| ");

        Vector2 lGlobalForce = lLocalDirection.Rotated(Rotation) * propulsionForce;
        Vector2 lGlobalOffset = lLocalPosition.Rotated(Rotation);

        base.ApplyForce(lGlobalForce, lGlobalOffset);
    }
}