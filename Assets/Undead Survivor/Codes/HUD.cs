using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Updates a single HUD text or slider element (EXP, level, kills, remaining time, health, or wave).
/// </summary>
public class HUD : MonoBehaviour
{
    public enum InfoType { Exp, Level, Kill, Time, Health, Wave }
    public InfoType type;
    [Tooltip("仅Wave类型使用：引用Spawner")]
    public Spawner spawner;

    Text myText;
    Slider mySlider;

    void Awake()
    {
        myText = GetComponent<Text>();
        mySlider = GetComponent<Slider>();
    }

    void LateUpdate()
    {
        switch (type)
        {
            case InfoType.Exp:
                float curExp = GameManager.instance.exp;
                float maxExp = GameManager.instance.nextExp[Mathf.Min(GameManager.instance.level, GameManager.instance.nextExp.Length - 1)];
                mySlider.value = curExp / maxExp;
                break;
            case InfoType.Level:
                myText.text = string.Format("Lv.{0:F0}", GameManager.instance.level);
                break;
            case InfoType.Kill:
                myText.text = string.Format("{0:F0}", GameManager.instance.kill);
                break;
            case InfoType.Time:
                float remainTime = GameManager.instance.maxGameTime - GameManager.instance.gameTime;
                int min = Mathf.FloorToInt(remainTime / 60);
                int sec = Mathf.FloorToInt(remainTime % 60);
                myText.text = string.Format("{0:D2}:{1:D2}", min, sec);
                break;
            case InfoType.Health:
                float curHealth = GameManager.instance.health;
                float maxHealth = GameManager.instance.MaxHealthWithLevel;
                mySlider.value = curHealth / maxHealth;
                break;
            case InfoType.Wave:
                if (spawner != null)
                    myText.text = string.Format("Wave {0}", spawner.Level + 1);
                break;
        }
    }
}
