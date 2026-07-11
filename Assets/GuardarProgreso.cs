using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GuardarProgreso : MonoBehaviour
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
    public void guardarprogres() 
    {
        GuardarDatos.Instancia.GuardarProgreso(NivelAGuardar);
    }
}
