using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIThinkPanel : MonoBehaviour {

    private static UIThinkPanel s_instance = null;

    public static UIThinkPanel Instance
    {
        get { return s_instance; }
        private set { s_instance = value; }
    }

    public GameObject containerPanel;

    private void Awake()
    {
        s_instance = this;
    }

    // Use this for initialization
    void Start () {
		
	}
	
    public void SetState(bool bActive)
    {
        containerPanel.SetActive(bActive);
    }

	// Update is called once per frame
	void Update () {
		
	}
}
