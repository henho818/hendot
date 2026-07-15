using Godot;

public partial class TrackTargetLookAt : Camera3D
{
	[Export] public Node3D Target;
	[Export(PropertyHint.Range, "0.0,5.0,0.01")] public float RotationDuration = 0.5f;

	public override void _Process(double delta)
	{
		if (Target == null)
			return;

		LookAtTarget((float)delta);
	}

	private void LookAtTarget(float delta)
	{
		if (GlobalPosition.IsEqualApprox(Target.GlobalPosition))
			return;

		var currentQuat = GlobalTransform.Basis.GetRotationQuaternion();
		var desiredQuat = GlobalTransform.LookingAt(Target.GlobalPosition, Vector3.Up).Basis.GetRotationQuaternion();
		var weight = RotationDuration <= 0.0f ? 1.0f : Mathf.Clamp(delta / RotationDuration, 0.0f, 1.0f);

		var newTransform = GlobalTransform;
		newTransform.Basis = new Basis(currentQuat.Slerp(desiredQuat, weight));
		GlobalTransform = newTransform;
	}
}
