using System;
using UnityEngine;
using UnityEngine.UI;

namespace UltimateTicTacToe
{
    /// <summary>
    /// Stubbed replacement for the legacy 2018 Unity IAP v2 demo script.
    /// Keeps serialized fields and public methods intact for scene references.
    /// </summary>
    public class IAPCoreGame : MonoBehaviour
    {
        public GameObject productUITemplate;
        public RectTransform contentRect;
        public Button restoreButton;
        public Button loginButton;
        public Button validateButton;
        public Text versionText;

        public event Action<string> OnPurchaseSuccessEvent;
        public event Action<string, string> OnPurchaseFailedEvent;
        public event Action<bool> OnRestoreSuccessEvent;

        public void Init()
        {
            // Legacy Unity IAP v2 stubbed out for Unity 6 revival.
        }

        public void PurchaseButtonClick(string productID)
        {
            Debug.Log($"[IAPCoreGame Stub] Purchase requested for '{productID}' (IAP disabled).");
            OnPurchaseFailedEvent?.Invoke(productID, "IAP stubbed out");
        }

        public void RestoreButtonClick()
        {
            Debug.Log("[IAPCoreGame Stub] Restore requested (IAP disabled).");
            OnRestoreSuccessEvent?.Invoke(false);
        }
    }
}
