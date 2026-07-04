using Godot;
using System;

public partial class AttackControl : Node2D
{
	private Player player;
	private TileMapLayer actualmap;
	[Signal]
    public delegate void AttackEventHandler(int power, Vector2 playerPos);
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		player = GetParent<Player>();
		actualmap = GetNode<TileMapLayer>("../../Layers/ActualMapLayer");
	}
    public override void _UnhandledInput(InputEvent @event)
    {
		if (!IsInsideTree()) 
        {
        return; 
        }
        if(@event.IsActionPressed("attack"))
		{
			EmitSignal(SignalName.Attack, player.power, player.GlobalPosition);
		}
    }
}
