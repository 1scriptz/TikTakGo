using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class ChromaticAberrationScript : MonoBehaviour {

    [SerializeField] Material effectMaterial;
    [SerializeField] float redShift = 0;
    [SerializeField] float greenShift = .01f;
    [SerializeField] float blueShift = .02f;

    [SerializeField] string varNameRedShift = "_RedShift";
    [SerializeField] string varNameGreenShift = "_GreenShift";
    [SerializeField] string varNameBlueShift = "_BlueShift";
    
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        effectMaterial.SetFloat(varNameRedShift, redShift);
        effectMaterial.SetFloat(varNameBlueShift, blueShift);
        effectMaterial.SetFloat(varNameGreenShift, greenShift);
        Graphics.Blit(source, destination, effectMaterial);
    }

    private void LateUpdate()
    {
     /*   if(Random.Range(0, 10000) < 9000)
        {
            blueShift = 0;// Random.Range(0, .004f);
            redShift = 0;// Random.Range(0, .004f);
            return;
        }
        redShift = Random.Range(0, -.009f);
        blueShift = Random.Range(0, .009f);
        //greenShift = Random.Range(0, .004f);*/
    }
}
