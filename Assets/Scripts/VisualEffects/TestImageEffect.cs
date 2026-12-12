using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestImageEffect : MonoBehaviour {

    public RenderTexture tex;
	// Use this for initialization
	void Start () {
        tex = new RenderTexture(Screen.width, Screen.height, 0);
        GetComponent<Camera>().targetTexture = tex;
	}
    public Material material;
   /* private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        Graphics.Blit(source, destination, material);
    }*/

  
    // Update is called once per frame
    void Update () {
		
	}
}
