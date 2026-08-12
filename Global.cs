using Godot;
using System;
using System.Collections.Generic;

public partial class Global : Node
{
    public Node CurrentScene { get; set; }
	public bool isChangingScene = false;
	public bool isitfirstLoad = true;
	public const string iswall = "iswall"; //
    public const string useKey = "useKey";
	public const string itemindex = "Item Index";//
	public const string Playershp = "hp";
	public const string sword = "sword";
	public const string power = "power";
	public const string isgotoanother = "isgotoanother";
    public const string candle = "candle";
    public const string shield = "shield";
    public const string potionS = "potionS";
    public const string potionL = "potionL";
    public const string key = "key";
    public const string treasure = "treasure";
	//the gray tile coodination for darktilegrid
	public static Vector2I gray = new Vector2I(28, 1);
	public static Vector2I black = new Vector2I(9, 1);
   public static Levels levels = 0;
	public int playerHP;
    public int maxHP = 100;
	public int playerPower;
    public int playerShield = 0;
	public int playerSight = 3;
	public string playerAnime = "default";
    public int playerattackDistance = 1;
    public int candlefire = 0;
    public int MapN = 1;
    public int treasures = 0;

    public List<string> infoOfitems = new List<string>();
    public int turn = 0;

    public override void _Ready()
    {
        Viewport root = GetTree().Root;
        // Using a negative index counts from the end, so this gets the last child node of `root`.
        CurrentScene = root.GetChild(-1);
    }
    public void InitializeVars()
    {
        
    isitfirstLoad = true;
    levels = 0;
    playerHP = 0;
    maxHP = 100;             
    playerPower = 0;          
    playerShield = 0;
    playerSight = 3;          
    playerAnime = "default";
    playerattackDistance = 1;
    candlefire = 0;
    turn = 0;
    MapN = 1;
    treasures = 0;
    //clear the list
    infoOfitems.Clear(); 

    }
	public void GotoScene(string path)
{
	if (isChangingScene) 
        {
            return; 
        }
		isChangingScene = true;
    // This function will usually be called from a signal callback,
    // or some other function from the current scene.
    // Deleting the current scene at this point is
    // a bad idea, because it may still be executing code.
    // This will result in a crash or unexpected behavior.

    // The solution is to defer the load to a later time, when
    // we can be sure that no code from the current scene is running:
	isitfirstLoad = false;
    CallDeferred(MethodName.DeferredGotoScene, path);
}

public void DeferredGotoScene(string path)
{
	isitfirstLoad = false;
	if (IsInstanceValid(CurrentScene))
        {
            CurrentScene.Free(); 
            // 참고: CurrentScene.QueueFree(); 를 쓰셔도 좋습니다.
        }

    // Load a new scene.
    var nextScene = GD.Load<PackedScene>(path);

    // Instance the new scene.
    CurrentScene = nextScene.Instantiate();

    // Add it to the active scene, as child of root.
    GetTree().Root.AddChild(CurrentScene);

    // Optionally, to make it compatible with the SceneTree.change_scene_to_file() API.
    GetTree().CurrentScene = CurrentScene;
	isChangingScene = false;
}
}

[Flags]
public enum Levels{
    easy = 0,
    medium = 1,
    LetsGo = 2,
}