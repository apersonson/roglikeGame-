using Godot;
using System;
using System.Security.Authentication.ExtendedProtection;

public partial class InventoryONOFFButton : TextureButton
{
	TextureRect textureRect;
	public override void _Ready()
	{
		textureRect = GetNode<TextureRect>("%TextureRect");
		Pressed += Toggle;
	}
	private void Toggle()
	{
		if(textureRect.Visible)
		{
			textureRect.Visible = false;
			return;
		}
		textureRect.Visible = true;
	} 
}
