using Godot;
using System;

public partial class MovingPlatform : MovingProp, IActivatable, IAnimatableBody
{

	[Export]
	float maxOffset = 3.8f;
	
	Node3D baseNode;



	public override void _Ready()
	{
		baseNode = (Node3D) GetNode("Base");
		baseNode.TopLevel = true;

		// move baseNode
		baseNode.GlobalPosition = baseNode.GlobalPosition + Vector3.Up * maxOffset;

		base._Ready();
	}
}