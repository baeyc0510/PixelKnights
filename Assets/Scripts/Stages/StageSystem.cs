using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StageSystem : MonoBehaviour
{
    
    public static StageSystem Instance { get; private set; }

    public int CurrentStage { get; set; }

    private void Awake()
    {
        
        Instance = this;

    }

}
