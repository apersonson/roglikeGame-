using Godot;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using System.Transactions;

public partial class Inventory : TextureRect
{
	 [Signal]
    public delegate void HandUseEventHandler();//used in buttoncell
	[Signal]
	public delegate void CandleFillEventHandler();//used in buttoncell
	[Signal]
    public delegate void AlertEventHandler(string text);//used in buttoncell
	private Global global;
	Player player;
	GridContainer gridContainer;
	ButtonCell textureButton;

	public List<ButtonCell> items = new List<ButtonCell>();
	public override void _Ready()
	{
		global = GetNode<Global>("/root/Global");
		gridContainer = GetNode<GridContainer>("./GridContainer");
		textureButton = GetNode<ButtonCell>("../ButtonCell");
		player = GetNode<Player>("../../../Player");
		player.SomethingChanged += NormalItemADD;
		Visible = false;
		if(!global.isitfirstLoad)
		{
			foreach(var item in global.infoOfitems)
			{
				ItemADD(item);
			}
			 
		}
	
	
	}
	private void ItemADD(string diff)
	{
		ButtonCell dupedButton = (ButtonCell)textureButton.Duplicate();
		items.Add(dupedButton);
		gridContainer.AddChild(dupedButton);
		dupedButton.whatItemButton = diff;
		dupedButton.index = items.Count-1; 
		if(diff == Global.candle)
		{
			dupedButton.ChangeTexture(98f, 128f, 12f, 16f);
			
		}
		else if(diff == Global.sword)
		{
			dupedButton.ChangeTexture(0f, 0f, 16f, 15f);
		}
		else if(diff == Global.shield)
		{
			dupedButton.ChangeTexture(17f, 48f, 14f, 16f);

		}
		else if(diff == Global.potionS)
		{
			dupedButton.ChangeTexture(64f, 48f, 16f, 16f);

		}
		else if(diff == Global.potionL)
		{
			dupedButton.ChangeTexture(80f, 48f, 16f, 16f);

		}
		else if(diff == Global.key)
		{
			dupedButton.ChangeTexture(81f, 128f, 14f, 16f);

		}
		else if(diff == Global.treasure)
		{
			dupedButton.ChangeTexture(114f, 128f, 12f, 16f);

		}
		dupedButton.Visible = true;
	}
	private void NormalItemADD(string diff)
	{
		if(items.Count >= 16)
		{
			return;
		}
		ItemADD(diff);
		global.infoOfitems.Add(diff);

	}

}
