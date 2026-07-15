using Godot;

public partial class PlayerController : Node3D
{
	[Export(PropertyHint.Range, "0.0,50.0,0.1")] public float Speed = 5.0f;
	[Export(PropertyHint.Range, "0.0,100.0,0.1")] public float JumpForce = 10.0f;
	[Export(PropertyHint.Range, "0.0,10.0,0.01")] public float JumpTimeCutoff = 0.5f;

	private float _jumpHeldTime;
	private float _verticalVelocity;

	public override void _Process(double delta)
	{
		var dt = (float)delta;

		var inputDir = Vector3.Zero;

		if (Input.IsKeyPressed(Key.W))
			inputDir.Z -= 1.0f;
		if (Input.IsKeyPressed(Key.S))
			inputDir.Z += 1.0f;
		if (Input.IsKeyPressed(Key.A))
			inputDir.X -= 1.0f;
		if (Input.IsKeyPressed(Key.D))
			inputDir.X += 1.0f;

		var motion = Vector3.Zero;

		if (inputDir.Length() >= 0.001f)
			motion = inputDir.Normalized() * Speed * dt;

		if (Input.IsKeyPressed(Key.Space) && _jumpHeldTime < JumpTimeCutoff)
		{
			_jumpHeldTime += dt;
			_verticalVelocity += JumpForce * dt;
		}
		else if (!Input.IsKeyPressed(Key.Space))
		{
			_jumpHeldTime = 0.0f;
		}

		motion.Y = _verticalVelocity * dt;

		GlobalPosition += motion;
	}
}