using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AbilitiesStorage : MonoBehaviour
{

    [SerializeField] private AbilitiesStore[] abilities;


    public AbilitiesStore GetAbilityStoreByIndex(int index)
    {
        foreach (AbilitiesStore store in abilities)
        {
            if ((int)store.index == index)
            {
                return store;
            }
        }
        return null;
    }

    public AbilitiesStore GetAbilityStoreByTypeAndIndex(Abilities.Types type, int index)
    {
        foreach (AbilitiesStore store in abilities)
        {
            if (store.type == type)
            {
                if (Abilities.Types.attack == type && (int)store.attackIndex == index || Abilities.Types.support == type && (int)store.deffenceIndex == index)
                {
                    return store;
                }
            }
        }
        return null;
    }

    public Sprite GetAbilitySprite(int index)
    {
        AbilitiesStore store = GetAbilityStoreByIndex(index);
        if (store != null)
        {
            return store.GetSprite();
        }
        return null;
    }

    public Sprite GetAbilitySprite(Abilities.Types type, int index)
    {
        AbilitiesStore store = GetAbilityStoreByTypeAndIndex(type, index);
        if (store != null)
        {
            return store.GetSprite();
        }
        return null;
    }

    public GameObject GetAbilityPrefab(int index)
    {
        AbilitiesStore store = GetAbilityStoreByIndex(index);
        if (store != null)
        {
            return store.GetPrefab();
        }
        return null;
    }

    public GameObject GetAbilityPrefab(Abilities.Types type, int index)
    {
        AbilitiesStore store = GetAbilityStoreByTypeAndIndex(type, index);
        if (store != null)
        {
            return store.GetPrefab();
        }
        return null;
    }

    public int AbilityCount()
    {
        return abilities.Length;
    }

    public Sprite GetGuideIconByIndex(Abilities.Types type, int index)
    {
        AbilitiesStore store = GetAbilityStoreByTypeAndIndex(type, index);
        if (store != null)
        {
            return store.GetGuideIcon();
        }
        return null;
    }

   
}
