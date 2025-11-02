using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using UnityEngine.UI;

public class AbilitiesStore : MonoBehaviour
{
    [SerializeField] private Index _index;
    [SerializeField] private Abilities.Types _type;
    [SerializeField] private Abilities.AttackSkills _attackIndex;
    [SerializeField] private Abilities.DefenceSkills _defenceIndex;

    [SerializeField] private Sprite icon;
    [SerializeField] private Sprite guideIcon;
    [SerializeField] private string titleKey;
    [SerializeField] private string discriptionKey;
    public GameObject prefab;

    public Index index => _index;
    public Abilities.Types type => _type;
    public Abilities.AttackSkills attackIndex => _attackIndex;
    public Abilities.DefenceSkills deffenceIndex => _defenceIndex;


    private string[] names =
    {
        "Line Attack",
        "Blinking",
        "Harpoon Shot",
        "Charged Strike",
        "Sticky Bomb",
        "Super Jump",
        "Multiplier",
        "Protective Shield",
        "Rocket Shot",
        "First Aid Kit",
        "Push",
        "Medal"
    };

    public enum Index
    {
        line_attack = 0,
        blinking = 1,
        harpoon_shot = 2,
        charged_strike = 3,
        sticky_bomb = 4,
        super_jump = 5,
        multiplier = 6,
        protective_shield = 7,
        rocket_shot = 8,
        first_aid_kit = 9,
        push = 10,
        medal = 11
    };

    public Sprite GetSprite()
    {
        return icon;
    }

    public GameObject GetPrefab()
    {
        return prefab;
    }

    public Sprite GetGuideIcon()
    {
        return guideIcon;
    }

    public string GetSkillTitle(bool capsLock = false)
    {
        return Localize.GetValue(titleKey, capsLock);
    }

    public string GetSkillDiscription(bool capsLock = false)
    {
        return Localize.GetValue(discriptionKey, capsLock);
    }
}
