using Godot;

public partial class TrackTargetFollow : Node3D
{
	[Export] public Node3D Target;
	[Export(PropertyHint.Range, "0.0,50.0,0.1")] public float Distance = 5.0f;
	[Export(PropertyHint.Range, "0.0,50.0,0.1")] public float Height = 2.0f;
	[Export(PropertyHint.Range, "0.0,10.0,0.01")] public float LerpDuration = 0.3f;

	public override void _Process(double delta)
	{
		if (Target == null)
			return;

		FollowTarget((float)delta);
	}

	private void FollowTarget(float delta)
	{
		var forward = -Target.GlobalTransform.Basis.Z;
		forward.Y = 0.0f;
		if (forward.Length() < 0.001f)
			forward = Vector3.Forward;
		forward = forward.Normalized();

		var desiredPosition = Target.GlobalPosition - forward * Distance + Vector3.Up * Height;

		if (LerpDuration <= 0.0f)
		{
			GlobalPosition = desiredPosition;
			return;
		}

		var weight = 1.0f - Mathf.Exp(-delta / LerpDuration);
		GlobalPosition = GlobalPosition.Lerp(desiredPosition, weight);
	}
}
