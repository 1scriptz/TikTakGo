using TMPro;
using UnityEngine;

namespace UltimateTicTacToe
{
    /// <summary>
    /// Stubbed PurchaseManager (legacy 2018 Unity IAP v2 removed for Unity 6 revival).
    /// </summary>
    public class PurchaseManager : Singleton<PurchaseManager>
    {
        [SerializeField] TMP_Text _textPurchaseStatus = null;
        [SerializeField] IAPCoreGame _iapCore;

        void Start()
        {
            if (_iapCore != null)
            {
                _iapCore.OnPurchaseFailedEvent += OnPurchaseFailed;
                _iapCore.OnPurchaseSuccessEvent += OnPurchaseComplete;
                _iapCore.OnRestoreSuccessEvent += OnRestoreComplete;
            }
        }

        void SetSubscriptionProductState(bool bActive)
        {
            if (GameSettings.Instance != null)
            {
                GameSettings.Instance.BSubscriptionActive = bActive;
            }
        }

        public void OnPurchaseComplete(string productId)
        {
            if (_textPurchaseStatus != null)
            {
                _textPurchaseStatus.text = "Purchase complete (stub): " + productId;
            }
            SetSubscriptionProductState(true);

            if (GameStateManager.Instance != null && GameStateManager.Instance.currentState == GameState.EntryScreen)
            {
                GameStateManager.Instance.currentState = GameState.MainMenu;
                UIEntryScreen.Instance.FadeOut(Direction.Left);
                UIMainMenu.Instance.FadeIn();
                if (UIEntryScreen.Instance.BFromLevelSelect)
                {
                    GameStateManager.Instance.currentState = GameState.LevelSelect;
                }
            }
        }

        public void OnRestoreComplete(bool bSuccess)
        {
            // No-op stub.
        }

        public void OnPurchaseFailed(string productId, string reason)
        {
            if (_textPurchaseStatus != null)
            {
                _textPurchaseStatus.text = $"Purchase unavailable ({reason})";
            }
        }

        public void OnClickPurchase(PurchasableItem item)
        {
            if (_iapCore != null && item != null)
            {
                _iapCore.PurchaseButtonClick(item.productID);
            }
        }

        public void OnClickRestore()
        {
            if (_iapCore != null)
            {
                _iapCore.RestoreButtonClick();
            }
        }
    }
}
