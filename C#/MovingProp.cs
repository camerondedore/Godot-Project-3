using Godot;
using System;

public partial class MovingProp : AnimatableBody3D, IActivatable, IAnimatableBody
{

	[Export]
	protected Vector3 openOffset = new Vector3(0, 3.3f, 0);
	[Export]
	protected AudioStream openingSound,
		openSound;
	[Export]
	protected float speed = 1f;
	[Export]
	protected bool open, // if true on start, will make platform start open
		saveToWorldData = false;

	protected AudioTools3d audio;
	protected Vector3 closedPosition,
		openPosition,
		startPostition,
		endPosition;
	protected float openCursor = 1;
	protected bool startedOpen;



	public override void _Ready()
	{
		// get nodes
		audio = (AudioTools3d) GetNode("Audio");
		
		closedPosition = GlobalPosition;
		openPosition = GlobalPosition + openOffset;

		startedOpen = open;

		// check saved data
        var wasActivated = WorldData.data.CheckActivatedObjects(this, closedPosition);

        if(wasActivated)
        {
			if(open == true)
			{
				// close the platform
				GlobalPosition = closedPosition;
				open = false;
			}
			else
			{
				// open the platform
				GlobalPosition = openPosition;
				open = true;
			}
		}
		else if(open == true)
		{
			GlobalPosition = openPosition;
		}
	}



	public override void _PhysicsProcess(double delta)
	{
		if(openCursor < 1)
		{
			openCursor += ((float)delta) * speed;

			GlobalPosition = SineInterpolator.HalfInterpolate(startPostition, endPosition, openCursor);

			// check if door completed opening
			if(openCursor >= 1 && open)
			{
				Opened();
			}

			if(openCursor >= 1 && open == false)
			{
				Closed();
			}
		}
	}



	public virtual void Activate()
	{
		if(open == false)
		{
			// target closed position
			startPostition = closedPosition;
			endPosition = openPosition;
		}
		else
		{
			// target open position
			startPostition = openPosition;
			endPosition = closedPosition;
		}
		
		open = !open;

		// invert cursor
		openCursor = 1f - openCursor;

		// play looping audio
		audio.PlayLoopingSound(openingSound, 0.1f);     
		
		if(saveToWorldData == true)
        {
			if(open != startedOpen)
			{
				// current state is different from start state
				// save to activated objects
				WorldData.data.ActivateObject(this, closedPosition);
			}
			else
			{
				// current state is the same as start state
				// remove from activated objects
				WorldData.data.DeactivateObject(this, closedPosition);
			}
        }
	}



	public virtual void Deactivate()
	{
		// nothing to do
	}



	protected void Closed()
	{
		audio.PlaySound(openSound, 0.15f);
	}



	protected void Opened()
	{
		audio.PlaySound(openSound, 0.15f);
	}



    public bool IsMoving()
    {
        return openCursor < 1f;
    }
}
