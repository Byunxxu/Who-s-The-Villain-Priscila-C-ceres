using System.Collections;
using System.Collections.Generic;
using Unity.Services.Analytics;
using UnityEngine;

public class EventoLevelComplete : MonoBehaviour
{
    public int NivelAGuardar;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
public void Enviar()
    {
        Unity.Services.Analytics.CustomEvent levelcompleteEvent = new Unity.Services.Analytics.CustomEvent("LevelComplete")
            {
                { "level", NivelAGuardar },
 
            };
        AnalyticsService.Instance.RecordEvent(levelcompleteEvent);
        AnalyticsService.Instance.Flush();

    }
}
