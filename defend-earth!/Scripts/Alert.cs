using Godot;
using System;

public partial class Alert : Label
{
	Inventory inventory;
	public override void _Ready()
	{
		inventory = GetParent().GetNode<Inventory>("TextureRect");
		inventory.Alert += DoAlert;
				Visible = false;

	}
	private async void DoAlert(string TEXT)
	{
		GlobalPosition = GetGlobalMousePosition();
		Text = TEXT;
		Visible = true;
			if (!IsInsideTree()) {return; }
  		await ToSignal(GetTree().CreateTimer(0.7f), SceneTreeTimer.SignalName.Timeout);
		if (!GodotObject.IsInstanceValid(this) || !IsInsideTree())
		{
          return;
		}
		Visible = false;
	}
}
