using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Controls the level-up modal panel, pausing gameplay and presenting three distinct random upgrade choices.
/// </summary>
public class LevelUp : MonoBehaviour
{
    RectTransform rect;
    Item[] items;

    void Awake()
    {
        rect = GetComponent<RectTransform>();
        items = GetComponentsInChildren<Item>(true);
    }

    /// <summary>Displays the level-up modal, pauses gameplay, and enables the BGM low-pass/high-pass effect.</summary>
    public void show()
    {
        Next();
        rect.localScale = Vector3.one;
        GameManager.instance.Stop();
        AudioManager.instance.PlaySfx(AudioManager.Sfx.LevelUp);
        AudioManager.instance.EffectBgm(true);
    }

    /// <summary>Hides the level-up modal and resumes gameplay.</summary>
    public void hide()
    {
        rect.localScale = Vector3.zero;
        GameManager.instance.Resume();
        AudioManager.instance.PlaySfx(AudioManager.Sfx.Select);
        AudioManager.instance.EffectBgm(false);
    }

    /// <summary>Programmatically grants the upgrade item at <paramref name="index"/> (used for starting weapons).</summary>
    /// <param name="index">Index in the child <see cref="Item"/> list.</param>
    public void Select(int index)
    {
        if (items == null || items.Length == 0)
        {
            rect = GetComponent<RectTransform>();
            items = GetComponentsInChildren<Item>(true);
        }
        if (index < items.Length)
            items[index].OnClick();
    }

    void Next()
    {
        // 1. 所有物品禁用
        foreach (Item item in items)
        {
            item.gameObject.SetActive(false);
        }

        // 2. 随机三个不重复物品启用
        int[] ran = new int[3];
        while (true)
        {
            ran[0] = Random.Range(0, items.Length);
            ran[1] = Random.Range(0, items.Length);
            ran[2] = Random.Range(0, items.Length);
            if (ran[0] != ran[1] && ran[0] != ran[2] && ran[1] != ran[2])
                break;
        }

        for (int index = 0; index < ran.Length; index++)
        {
            Item ranItem = items[ran[index]];
            ranItem.gameObject.SetActive(true);
            // 确保按钮可交互(溢出升级不再禁用)
            Button btn = ranItem.GetComponent<Button>();
            if (btn != null) btn.interactable = true;
        }
    }
}
