using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIAnimationScript : MonoBehaviour {

    [SerializeField] Animator _animator = null;
    [SerializeField] string _parameterNameFadeIn = "FadeIn";
    [SerializeField] string _parameterNameFadeOut = "FadeOut";

    int _parameterHashFadeIn = -1;
    int _parameterHashFadeOut = -1;
    // Use this for initialization
    void Start () {
        _parameterHashFadeIn = Animator.StringToHash(_parameterNameFadeIn);
        _parameterHashFadeOut = Animator.StringToHash(_parameterNameFadeOut);
    }

    /// <summary>
    /// For objects that are spawned and instantly deactivated, this function can be called to initialize the variables before they are used
    /// </summary>
    public void Init()
    {
        _parameterHashFadeIn = Animator.StringToHash(_parameterNameFadeIn);
        _parameterHashFadeOut = Animator.StringToHash(_parameterNameFadeOut);
    }


    public bool bFadedIn = false;

    public void FadeIn()
    {
        _animator.SetTrigger(_parameterHashFadeIn);
        bFadedIn = true;
    }
    
    public void FadeOut()
    {
        _animator.SetTrigger(_parameterHashFadeOut);
        bFadedIn = false;    
    }
	// Update is called once per frame
	void Update () {
		
	}
}
