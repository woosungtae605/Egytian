using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EnemyBinding : MonoBehaviour
{
    [Header("Text")]
    [SerializeField] private TextMeshProUGUI turnText;
    [SerializeField] private TextMeshProUGUI hpText;
    [SerializeField] private TextMeshProUGUI attackText;
    [field: SerializeField] public TextMeshProUGUI skillText { get; private set; }

    [Header("Image")]
    [SerializeField] private Image profile;
    [SerializeField] private Image typeImage;

    [Header("typeImage")]
    [SerializeField] private Sprite fireImage;
    [SerializeField] private Sprite sandImage;
    [SerializeField] private Sprite waterImage;
    [SerializeField] private Sprite grassImage;

    [Header("Sens")]
    [SerializeField] private EnemySkillDescriptionUI sensPoint;


    public Enemy enemy { get; private set; }

    public void Initialize(Enemy enemy)
    {
        this.enemy = enemy;
    }

    private void Start()
    {
        SpriteUpdate();
    }

    public void SensPointActiveFalse()
    {
        sensPoint.InformationPanelActive(false);
        sensPoint.gameObject.SetActive(false);
    }
    public void SensPointActiveTrue() => sensPoint.gameObject.SetActive(true);

    public void TextUpdate()
    {
        turnText.text = $"{enemy.Status.Turn:0}";
        hpText.text = $"Hp : {enemy.Status.Hp:0}";
        attackText.text = $"Atk : {enemy.Status.Attack:0}";
    }

    public void SpriteUpdate()
    {
        profile.sprite = enemy.enemySO.enemyProfile;
    }

    public void SelectCardTypeImage()
    {
        switch (enemy.Status.cardType)
        {
            case CardType.Fire:
                typeImage.sprite = fireImage;
                break;
            case CardType.Ground:
                typeImage.sprite = sandImage;
                break;
            case CardType.Water:
                typeImage.sprite = waterImage;
                break;
            case CardType.Sky:
                typeImage.sprite = grassImage;
                break;
        }
    }
}
