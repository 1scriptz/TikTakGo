using System.Collections.Generic;
using UltimateTicTacToe;
using UnityEngine;

public class AdsManager : Singleton<AdsManager>
{
    [SerializeField] bool _bTest = true;
    [SerializeField] List<string> _testDeviceIds;
    [Tooltip("Minimum number of seconds to wait before showing the next ad.")]
    [SerializeField] float _minAdIntervalSeconds = 20;
    [Tooltip("Number of seconds to wait before ad is shown in the game over screen.")]
    [SerializeField] float _adShowDelayOnGameOver = 1.3f;
    [SerializeField] string interstitialAdIdAndroid = "";
    [SerializeField] string interstitialAdIdIOS = "";

    protected override void Awake()
    {
        base.Awake();
    }

    void Start()
    {
        // Legacy 2018 GoogleMobileAds SDK stubbed out for Unity 6 revival.
    }

    public void LoadInterstitial()
    {
        // No-op stub.
    }

    public void ShowInterstitial()
    {
        // No-op stub.
    }
}
