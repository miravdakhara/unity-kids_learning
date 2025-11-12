using DG.Tweening;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Android;
using GoogleMobileAds.Ump.Api;

#if UNITY_IOS
using Unity.Notifications.iOS;
using Unity.Advertisement.IosSupport;
#endif
#if UNITY_ANDROID
using Unity.Notifications.Android;
using UnityEngine.Android;
#endif

public class HomeSceneUIHandler : MonoBehaviour
{
    public GameObject logo;
    public Image slider;
    public TextMeshProUGUI textPercentage;
    public float fillTime = 3f;
    private float percentage;

    [Header("<---- Internet Panel ---->")]
    public GameObject internetPanel;

    private void Awake()
    {
        Application.targetFrameRate = 60;
    }

    void Start()
    {

        #if UNITY_IOS
        // check with iOS to see if the user has accepted or declined tracking
        var status = ATTrackingStatusBinding.GetAuthorizationTrackingStatus();

        if (status == ATTrackingStatusBinding.AuthorizationTrackingStatus.NOT_DETERMINED)
        {
             ATTrackingStatusBinding.RequestAuthorizationTracking();
        }
        #endif

        slider.fillAmount = 0;
        Animate();
        StartCoroutine(FillSlider());

        /*if (!IsConnectedToInternet())
        {
            internetPanel.SetActive(true);
            Time.timeScale = 0f;
        }*/

#if UNITY_IOS
        StartCoroutine(RequestIOSAuthorization());
#elif UNITY_ANDROID
        RequestAndroidNotificationPermission();
#endif

      //  ShowConsentDialog();
    }

    public void ClickOnStartGame()
    {
        DOTween.KillAll();
        SceneManager.LoadScene("GameScene");
    }

    void ShowConsentDialog()
    {
        // Create a UMP Request Parameters object.
        ConsentRequestParameters request = new ConsentRequestParameters();

        // Check if the consent form is required.
        ConsentInformation.Update(request, (FormError error) =>
        {
            if (error != null)
            {
                Debug.Log("Error loading UMP Consent: " + error.Message);
            }
            else
            {
                // Check if a consent form needs to be shown
                if (ConsentInformation.IsConsentFormAvailable())
                {
                    LoadForm();
                }
            }
        });
    }

    void LoadForm()
    {
        // Load and show the consent form.
        ConsentForm.Load((ConsentForm form, FormError error) =>
        {
            if (error == null)
            {
                // Show the consent form to the user
                form.Show((FormError showError) =>
                {
                    if (showError == null)
                    {
                        // Consent form displayed successfully
                        Debug.Log("Consent form displayed successfully.");
                    }
                    else
                    {
                        Debug.Log("Error showing consent form: " + showError.Message);
                    }
                });
            }
            else
            {
                Debug.Log("Error loading consent form: " + error.Message);
            }
        });
    }

    void Animate()
    {
        // Animate the scale from (0, 0) to (1, 1)
        logo.GetComponent<RectTransform>().localScale = Vector3.zero; // Set initial scale to 0
        logo.GetComponent<RectTransform>().DOScale(Vector3.one, 1f)
            .SetEase(Ease.InOutSine);

        // Animate the alpha from 0 to 1
        Color initialColor = logo.GetComponent<Image>().color;
        logo.GetComponent<Image>().color = new Color(initialColor.r, initialColor.g, initialColor.b, 0); // Set initial alpha to 0
        logo.GetComponent<Image>().DOColor(new Color(initialColor.r, initialColor.g, initialColor.b, 1), 1f)
            .SetEase(Ease.InOutSine);
    }

    IEnumerator FillSlider()
    {
        float elapsedTime = 0f;

        while (elapsedTime < fillTime)
        {
            elapsedTime += Time.deltaTime;
            slider.fillAmount = Mathf.Clamp01(elapsedTime / fillTime);
            percentage = slider.fillAmount * 100;
            textPercentage.text = $"{percentage:0}%";
            if (percentage > 20)
            {
                //  apiScrips.enabled = true;
                SceneManager.LoadScene("GameScene");
            }
            yield return null;
        }
        slider.fillAmount = 1;
    }

    private void OnDisable()
    {
        DOTween.KillAll();
    }

#if UNITY_IOS
    // IOS Notification Permission
    private IEnumerator RequestIOSAuthorization()
    {
        var authorizationOption = new AuthorizationRequest(AuthorizationOption.Alert | AuthorizationOption.Badge | AuthorizationOption.Sound,true);
        while (!authorizationOption.IsFinished)
        {
            yield return null;
        }
    }
#endif

#if UNITY_ANDROID
    // Android Notification Permission
    private void RequestAndroidNotificationPermission()
    {
        // Check for Android 13+ (API level 33) and request POST_NOTIFICATIONS permission if needed
        if (Application.platform == RuntimePlatform.Android && AndroidVersionCheck())
        {
            if (!Permission.HasUserAuthorizedPermission("android.permission.POST_NOTIFICATIONS"))
            {
                Permission.RequestUserPermission("android.permission.POST_NOTIFICATIONS");
            }
        }
    }

    private bool AndroidVersionCheck()
    {
        // Check if the device's Android version is 13 or higher (API level 33)
        return (new AndroidJavaClass("android.os.Build$VERSION").GetStatic<int>("SDK_INT") >= 33);
    }

#endif

    public bool IsConnectedToInternet()
    {
        if (Application.internetReachability == NetworkReachability.NotReachable)
        {
            return false;
        }
        else if (Application.internetReachability == NetworkReachability.ReachableViaCarrierDataNetwork)
        {
            return true;
        }
        else if (Application.internetReachability == NetworkReachability.ReachableViaLocalAreaNetwork)
        {
            return true;
        }

        return false;
    }

    public void ClickOnCheckInternet()
    {
        if (IsConnectedToInternet())
        {
            Time.timeScale = 1.0f;
            internetPanel.SetActive(false);
        }
    }

}
