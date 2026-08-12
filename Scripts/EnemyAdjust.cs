using Godot;
using System;
using System.Collections.Generic;
//used ai for some repeating works
public partial class EnemyAdjust : Node2D
{
    [Export] private PackedScene enemy;
    [Export] private TileMapLayer actualmap;

    List<Vector2I> coordis = new List<Vector2I>();
    List<Vector2> sizes = new List<Vector2>();
    List<string> spnames = new List<string>();
    List<int> maxhps = new List<int>();
    
    // 공격력과 공격거리를 담을 리스트 추가
    List<int> attacks = new List<int>();
    List<int> attackdistances = new List<int>();

    public override void _Ready()//attackdistance:over 2, less than 7
    {
        string currentScenePath = GetTree().CurrentScene.SceneFilePath;
        if(Global.levels == Levels.easy)
        {
            if(currentScenePath == "res://Maps/map_2.tscn")
            {
                AddingEnemy(new Vector2I(28, -13), new Vector2(0.3f, 0.3f), "default", 70, 20, 2);
                AddingEnemy(new Vector2I(49, -24), new Vector2(0.6f, 0.6f), "boss", 210, 20, 2);
            }
            else if(currentScenePath == "res://Maps/map_3.tscn")
            {
                AddingEnemy(new Vector2I(14, -23), new Vector2(0.3f, 0.3f), "default", 70, 20, 2);
                AddingEnemy(new Vector2I(18, -23), new Vector2(0.3f, 0.3f), "default", 70, 20, 2);
                AddingEnemy(new Vector2I(120, -33), new Vector2(0.3f, 0.3f), "boss", 105, 20, 2);
                AddingEnemy(new Vector2I(125, -33), new Vector2(0.3f, 0.3f), "default", 70, 20, 2);
                AddingEnemy(new Vector2I(93, -25), new Vector2(0.3f, 0.3f), "boss", 105, 20, 2);
                AddingEnemy(new Vector2I(158, -17), new Vector2(0.4f, 0.4f), "golem", 189, 90, 3);
            }
        }
        if(Global.levels == Levels.medium)
        {
            if(currentScenePath == "res://Maps/game_medium.tscn")
            {
                AddingEnemy(new Vector2I(3, -14), new Vector2(0.3f, 0.3f), "default", 70, 20, 2);
                AddingEnemy(new Vector2I(37, -15), new Vector2(0.3f, 0.3f), "default", 70, 20, 2);
            }
            else if(currentScenePath == "res://Maps/map_2.tscn")
            {
                AddingEnemy(new Vector2I(28, -13), new Vector2(0.6f, 0.6f), "boss", 210, 20, 2);
                AddingEnemy(new Vector2I(54, -24), new Vector2(0.4f, 0.4f), "golem", 189, 90, 3);
            }
            else if(currentScenePath == "res://Maps/map_3.tscn")
            {
                AddingEnemy(new Vector2I(15, -23), new Vector2(0.3f, 0.3f), "default", 70, 20, 2);
                AddingEnemy(new Vector2I(15, -22), new Vector2(0.3f, 0.3f), "default", 70, 20, 2);
                AddingEnemy(new Vector2I(15, -21), new Vector2(0.3f, 0.3f), "default", 70, 20, 2);
                AddingEnemy(new Vector2I(16, -23), new Vector2(0.3f, 0.3f), "default", 70, 20, 2);
                AddingEnemy(new Vector2I(16, -22), new Vector2(0.3f, 0.3f), "default", 70, 20, 2);
                AddingEnemy(new Vector2I(16, -21), new Vector2(0.3f, 0.3f), "default", 70, 20, 2);
                AddingEnemy(new Vector2I(17, -23), new Vector2(0.3f, 0.3f), "default", 70, 20, 2);
                AddingEnemy(new Vector2I(17, -22), new Vector2(0.3f, 0.3f), "default", 70, 20, 2);
                AddingEnemy(new Vector2I(17, -21), new Vector2(0.3f, 0.3f), "default", 70, 20, 2);
                AddingEnemy(new Vector2I(93, -26), new Vector2(0.4f, 0.4f), "magicgolem", 70, 13, 6);
                AddingEnemy(new Vector2I(119, -36), new Vector2(0.3f, 0.3f), "boss", 105, 20, 2);
                AddingEnemy(new Vector2I(120, -32), new Vector2(0.4f, 0.4f), "magicgolem", 70, 13, 6);
                AddingEnemy(new Vector2I(140, -10), new Vector2(0.3f, 0.3f), "boss", 105, 20, 2);
                AddingEnemy(new Vector2I(155, -10), new Vector2(0.3f, 0.3f), "default", 70, 20, 2);
                AddingEnemy(new Vector2I(156, -10), new Vector2(0.3f, 0.3f), "default", 70, 20, 2);
                AddingEnemy(new Vector2I(155, -11), new Vector2(0.3f, 0.3f), "default", 70, 20, 2);
                AddingEnemy(new Vector2I(156, -11), new Vector2(0.3f, 0.3f), "default", 70, 20, 2);
                AddingEnemy(new Vector2I(160, -12), new Vector2(0.4f, 0.4f), "magicgolem", 70, 13, 6);
                AddingEnemy(new Vector2I(168, -18), new Vector2(0.4f, 0.4f), "golem", 189, 90, 3);

            }
        }
        
        // 매개변수로 새로 만든 리스트들 추가 전달
        EnemyIns(coordis, sizes, spnames, maxhps, attacks, attackdistances);
    }

    private void EnemyIns(List<Vector2I> coords, List<Vector2> sizs, List<string> spnams, List<int> maxhps, List<int> attks, List<int> attkdsts)
    {
        for(int i = 0; i < coords.Count; i++)
        {
            EnemySkel dupedenemy = enemy.Instantiate<EnemySkel>();
            AddChild(dupedenemy);
            AnimatedSprite2D enemysp = dupedenemy.GetNode<AnimatedSprite2D>("AnimatedSprite2D");
            enemysp.Animation = spnams[i];
            dupedenemy.enemyMaxHP = maxhps[i];
            dupedenemy.enemyHP = maxhps[i];
            
            // 새로 추가된 공격력, 공격거리 변수 설정 (작성해주신 철자 그대로 사용)
            dupedenemy.attack = attks[i];
            dupedenemy.attackdistance = attkdsts[i];

            // Set position (must be done after AddChild)
            dupedenemy.Scale = sizs[i];
            dupedenemy.GlobalPosition = actualmap.MapToLocal(coords[i]);
        }
        
        coordis.Clear();
        sizes.Clear();
        spnames.Clear();
        // 메모리 관리를 위해 사용 끝난 리스트 초기화
        attacks.Clear();
        attackdistances.Clear();
    }
    
    // 공격력과 공격거리 매개변수 추가
    private void AddingEnemy(Vector2I coordi, Vector2 size, string spname, int maxhp, int attack, int attackDistance)
    {
        coordis.Add(coordi);
        sizes.Add(size);
        spnames.Add(spname);
        maxhps.Add(maxhp);
        // 리스트에 데이터 추가
        attacks.Add(attack);
        attackdistances.Add(attackDistance);
    }
}