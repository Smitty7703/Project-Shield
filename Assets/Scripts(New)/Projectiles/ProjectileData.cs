using UnityEngine;

[CreateAssetMenu(fileName = "ProjectileData", menuName = "Gameplay/Projectile")]
public class ProjectileData : ScriptableObject
{
    public float speed;
    public int killScore;
    public int dmg;
}
