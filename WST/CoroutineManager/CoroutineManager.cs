using System.Collections;
using UnityEngine;

public class CoroutineManager : MonoSingleton<CoroutineManager>
{
    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(gameObject);
    }
    
    public void StartCorou(IEnumerator enumerator)
    {
        StartCoroutine(enumerator);
    }

}
