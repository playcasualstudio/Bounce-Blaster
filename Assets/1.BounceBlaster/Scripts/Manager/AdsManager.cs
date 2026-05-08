using UnityEngine;
using GoogleMobileAds.Api;
using System;

public interface IInterstitialAdProvider
{
    bool IsInterstitialReady();
    void LoadInterstitial();
    void ShowInterstitial();
}

public class AdsManager : MonoBehaviour, IInterstitialAdProvider
{
    public static AdsManager Instance;

#if UNITY_ANDROID
    [SerializeField] private string bannerAdUnitId = "ca-app-pub-9663524483810022~8372968169";
    [SerializeField] private string interstitialAdUnitId = "ca-app-pub-9663524483810022~8372968169";
    [SerializeField] private string rewardedAdUnitId = "ca-app-pub-9663524483810022~8372968169";
#elif UNITY_IOS
    private string bannerAdUnitId = "ca-app-pub-9663524483810022~8372968169";
    private string interstitialAdUnitId = "ca-app-pub-9663524483810022/1368576111";
    private string rewardedAdUnitId = "ca-app-pub-9663524483810022/7690441881";
#else
    private string bannerAdUnitId = "unused";
    private string interstitialAdUnitId = "unused";
    private string rewardedAdUnitId = "unused";
#endif

    private BannerView bannerView;
    private InterstitialAd interstitialAd;
    private RewardedAd rewardedAd;
    private bool adsEnabled = true;

    [Header("Interstitial Ad Tracking")]
    [SerializeField] private int interstitialFailInterval = 3;
    public static int InterstitialFailCount { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        if (interstitialFailInterval <= 0)
            interstitialFailInterval = 3;
    }

    private void Start()
    {
        InitializeAds();
    }

    // ================= INITIALIZE =================
    private void InitializeAds()
    {
        if (!adsEnabled)
        {
            Debug.Log("AdMob initialization skipped (ads disabled)");
            return;
        }

        MobileAds.Initialize((InitializationStatus status) =>
        {
            Debug.Log("AdMob Initialized");

            RequestBanner();
            LoadInterstitial();
            LoadRewarded();
        });
    }

    // ================= BANNER =================
    public void RequestBanner()
    {
        if (!adsEnabled)
        {
            Debug.Log("RequestBanner skipped (ads disabled)");
            return;
        }
        if (bannerView != null)
        {
            bannerView.Destroy();
            bannerView = null;
        }

        bannerView = new BannerView(
            bannerAdUnitId,
            AdSize.Banner,
            AdPosition.Bottom
        );

        bannerView.OnBannerAdLoaded += () =>
        {
            Debug.Log("Banner loaded");
            bannerView.Show();
        };

        bannerView.OnBannerAdLoadFailed += (LoadAdError error) =>
        {
            Debug.LogError("Banner failed: " + error);
        };

        AdRequest request = new AdRequest();
        bannerView.LoadAd(request);
    }

    public void ShowBanner()
    {
        if (!adsEnabled)
        {
            Debug.Log("ShowBanner skipped (ads disabled)");
            return;
        }
        if (bannerView != null)
            bannerView.Show();
        else
            RequestBanner();
    }

    public void HideBanner()
    {
        if (bannerView != null)
            bannerView.Hide();
    }

    // ================= INTERSTITIAL =================
    public void LoadInterstitial()
    {
        if (!adsEnabled)
        {
            Debug.Log("LoadInterstitial skipped (ads disabled)");
            return;
        }
        if (interstitialAd != null)
        {
            interstitialAd.Destroy();
            interstitialAd = null;
        }

        AdRequest request = new AdRequest();

        InterstitialAd.Load(interstitialAdUnitId, request,
            (InterstitialAd ad, LoadAdError error) =>
            {
                if (error != null)
                {
                    Debug.LogError("Interstitial failed: " + error);
                    return;
                }

                interstitialAd = ad;
                RegisterInterstitialEvents();
                Debug.Log("Interstitial loaded");
            });
    }

    public void ShowInterstitial()
    {
        if (!adsEnabled)
        {
            Debug.Log("ShowInterstitial skipped (ads disabled)");
            return;
        }

        if (interstitialAd != null && interstitialAd.CanShowAd())
        {
            interstitialAd.Show();
        }
        else
        {
            Debug.Log("Interstitial not ready");
        }
    }

    public void TryShowInterstitialAdOnGameOver()
    {
        InterstitialFailCount++;

        if (!ShouldShowInterstitial())
            return;

        if (IsInterstitialReady())
        {
            ShowInterstitial();
        }
        else
        {
            Debug.Log("AdsManager: Interstitial not ready, skipping.");
            LoadInterstitial();
        }
    }

    private bool ShouldShowInterstitial()
    {
        return interstitialFailInterval > 0 && InterstitialFailCount % interstitialFailInterval == 0;
    }

    public bool IsInterstitialReady()
    {
        return adsEnabled && interstitialAd != null && interstitialAd.CanShowAd();
    }

    private void RegisterInterstitialEvents()
    {
        interstitialAd.OnAdFullScreenContentClosed += () =>
        {
            Debug.Log("Interstitial closed");
            LoadInterstitial();
        };

        interstitialAd.OnAdFullScreenContentFailed += (AdError error) =>
        {
            Debug.LogError("Interstitial show failed: " + error);
            LoadInterstitial();
        };
    }

    // ================= REWARDED =================
    public void LoadRewarded()
    {
        if (!adsEnabled)
        {
            Debug.Log("LoadRewarded skipped (ads disabled)");
            return;
        }
        if (rewardedAd != null)
        {
            rewardedAd.Destroy();
            rewardedAd = null;
        }

        AdRequest request = new AdRequest();

        RewardedAd.Load(rewardedAdUnitId, request,
            (RewardedAd ad, LoadAdError error) =>
            {
                if (error != null)
                {
                    Debug.LogError("Rewarded failed: " + error);
                    return;
                }

                rewardedAd = ad;
                RegisterRewardedEvents();
                Debug.Log("Rewarded loaded");
            });
    }

    public void ShowRewarded(Action onRewardEarned = null)
    {
        if (!adsEnabled)
        {
            Debug.Log("ShowRewarded skipped (ads disabled)");
            return;
        }
        if (rewardedAd != null && rewardedAd.CanShowAd())
        {
            rewardedAd.Show((Reward reward) =>
            {
                Debug.Log("Reward earned: " + reward.Amount + " " + reward.Type);
                onRewardEarned?.Invoke();
            });
        }
        else
        {
            Debug.Log("Rewarded not ready");
            LoadRewarded();
        }
    }

    private void RegisterRewardedEvents()
    {
        rewardedAd.OnAdFullScreenContentClosed += () =>
        {
            Debug.Log("Rewarded closed");
            LoadRewarded();
        };

        rewardedAd.OnAdFullScreenContentFailed += (AdError error) =>
        {
            Debug.LogError("Rewarded show failed: " + error);
            LoadRewarded();
        };
    }

    // ================= CLEANUP =================
    private void OnDestroy()
    {
        bannerView?.Destroy();
        interstitialAd?.Destroy();
        rewardedAd?.Destroy();
    }

    public void DisableAds()
    {
        if (!adsEnabled) return;
        adsEnabled = false;
        Debug.Log("Ads disabled");
        // Destroy existing ads and hide banner
        bannerView?.Hide();
        bannerView?.Destroy();
        bannerView = null;

        interstitialAd?.Destroy();
        interstitialAd = null;

        rewardedAd?.Destroy();
        rewardedAd = null;
    }

    public void EnableAds()
    {
        if (adsEnabled) return;
        adsEnabled = true;
        Debug.Log("Ads enabled");
        // (Re)request and load ads
        RequestBanner();
        LoadInterstitial();
        LoadRewarded();
    }
}
