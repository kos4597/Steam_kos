using System;
using UnityEngine;

public abstract class SceneController : MonoBehaviour
{
    protected virtual void Awake(){}
    protected virtual void Start(){}
    public virtual void ClearScene(){}
}