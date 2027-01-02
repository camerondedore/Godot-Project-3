using Godot;
using System;

namespace PlayerCharacterComplex
{
    public partial class PlayerCharacterSuperStateJumpPad : PlayerCharacterSuperState
    {

        Vector3 initialVelocity,
            horizontalSpeed;
        float fallDistanceFromJumpNet;



        public override void RunState(double delta)
        {
            // get input
            var moveDirection = blackboard.GetMoveInput();

            var vel = blackboard.Velocity;
            
            if(blackboard.lockJumpPadVector == true)
            {
                // check for input
                if(moveDirection.LengthSquared() > 0)
                {
                    // set up velocity by adding input to jump pad velocity
                    vel.X = Mathf.Lerp(vel.X, initialVelocity.X + moveDirection.X * blackboard.speed, ((float) delta) * blackboard.acceleration * 0.25f);
                    vel.Z = Mathf.Lerp(vel.Z, initialVelocity.Z + moveDirection.Z * blackboard.speed, ((float) delta) * blackboard.acceleration * 0.25f);
                }
                else if(vel != initialVelocity)
                {
                    // lerp back to jump pad velocity
                    vel.X = Mathf.Lerp(vel.X, initialVelocity.X, ((float) delta) * blackboard.acceleration * 0.25f);
                    vel.Z = Mathf.Lerp(vel.Z, initialVelocity.Z, ((float) delta) * blackboard.acceleration * 0.25f);
                }		
            }
            else
            {
                // velocity not locked to jump pad velocity
                // set up velocity using input
                vel.X = Mathf.Lerp(vel.X, moveDirection.X * blackboard.speed, ((float) delta) * blackboard.acceleration * 0.25f);
                vel.Z = Mathf.Lerp(vel.Z, moveDirection.Z * blackboard.speed, ((float) delta) * blackboard.acceleration * 0.25f);
            }

            // apply gravity
            vel += EngineGravity.vector * ((float) delta);


            // apply velocity
            blackboard.Velocity = vel;

            blackboard.MoveAndSlide();

            // camera follow
            blackboard.cameraController.MoveToFollowCharacter(blackboard.verticalSpringArmTarget.GlobalPosition, blackboard.Velocity);


            if(moveDirection.LengthSquared() > 0)
            {
                // keep ledge detector rays relative to move input
                blackboard.ledgeDetector.LookAt(blackboard.GlobalPosition + moveDirection);
            }

            // get distance fallen from jump net start height
            fallDistanceFromJumpNet = blackboard.startHeight - blackboard.GlobalPosition.Y;


            if(blackboard.ledgeDetector.isOn == true && fallDistanceFromJumpNet > blackboard.fallDamageStartDistance)
            {
                // turn off ledge detection if fall damage will be taken when landing
                blackboard.ledgeDetector.TurnOff();
            }


            base.RunState(delta);
        }



        public override void StartState()
        {   
            // get initial jump pad velocity
            //  to be used for limiting movement
            initialVelocity = blackboard.Velocity;

            horizontalSpeed = Vector3.Zero;

            //blackboard.ySpeed = blackboard.Velocity.Y;
            
            blackboard.startHeight = blackboard.GlobalPosition.Y;

            // restart sub states
            if(subState != blackboard.subStateJumpPadIdle)
            {
                SetState(blackboard.subStateJumpPadIdle);
            }
            else
            {
                subState.StartState();
            }

            // enable jump net sound
            blackboard.characterJumpNetAudio.Activate(initialVelocity.Length());

            blackboard.ledgeDetector.TurnOn();
        }



        public override void EndState()
        {
            //base.EndState();

            blackboard.backBone.OverridePose = false;

            //blackboard.startHeight = blackboard.GlobalPosition.Y;

            blackboard.ledgeDetector.TurnOff();

            // disable jump net sound
            blackboard.characterJumpNetAudio.Deactivate();
        }



        public override State Transition()
        {
            // check for ledge if falling with bow that isn't drawn
            if(blackboard.bow.isDrawn == false && blackboard.Velocity.Y < 0 && blackboard.ledgeDetector.DetectingValidLedge())
            {
                // check that player input is pointing into ledge
                var movingIntoLedge = blackboard.ledgeDetector.GetLedgeWallNormal().AngleTo(blackboard.GetMoveInput()) > 1.571f;

                if(movingIntoLedge)
                {
                    // ledge grab
                    return blackboard.stateLedgeGrab;
                }
            }

            bool hardHit = horizontalSpeed.Length() > blackboard.speed;

            // hit something when using jump pad
            if(hardHit == true && blackboard.IsOnWall() && !blackboard.IsOnFloor())
            {
                // cancel bow draw
                blackboard.bow.CancelDraw();
                blackboard.crosshairAnimation.Play("crosshair-reset");

                blackboard.characterAudio.PlayJumpPadHitCancelSound();

                if(blackboard.Velocity.Y >= 0.0)
                {
                    // jump
                    return blackboard.stateJump;
                }
                else
                {
                    // fall
                    return blackboard.stateFall;
                }                
            }

            // get horizontal speed for next tic
            horizontalSpeed = blackboard.Velocity;
            horizontalSpeed.Y = 0;

            if(blackboard.IsOnFloor())
            {
                // check for fall damage
                if(fallDistanceFromJumpNet < blackboard.fallDamageStartDistance)
                {
                    // can only land with bow drawn if not taking fall damage
                    if(PlayerInput.fire1 > 0 && blackboard.bow.isDrawn)
                    {
                        // aim bow
                        return blackboard.stateBowAim;
                    }
                }

                // land
                return blackboard.stateLand;
            }

            return this;
        }
    }
}