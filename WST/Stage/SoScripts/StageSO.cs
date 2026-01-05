using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;


public abstract class StageSO : ScriptableObject
{
    public string key;
    public string SceneName;
    public string title;
    public string description;
    public Sprite stageimage;
    public Action Clicked;
    public virtual void BTNClick()
    {
        Clicked?.Invoke();
        FadeManager.Instance.FadeOut(SceneName);
    }
}
