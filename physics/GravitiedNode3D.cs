using Godot;

public partial class GravitiedNode3D : CharacterBody3D
{
	[Export(PropertyHint.Range, "0.0,50.0,0.1")] public float Gravity = 9.8f;

	public override void _PhysicsProcess(double delta)
	{
		var velocity = Velocity;

		if (!IsOnFloor())
			velocity.Y -= Gravity * (float)delta;

		Velocity = velocity;
		MoveAndSlide();
	}
}