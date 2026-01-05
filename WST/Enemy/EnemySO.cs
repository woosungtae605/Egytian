using UnityEngine;

[CreateAssetMenu(fileName = "Enemy", menuName = "WSTSO/EnemySO")]
public class EnemySO : ScriptableObject
{
    public Sprite enemyProfile;
    public string enemyName;
    public float Hp;
    public float Attack;
    public int turn;
    public float Defence;
    public int Gold;
    public CardType cardType;
}
