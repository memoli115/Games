using Firebase;
using Firebase.Auth;
using System;
using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Assets.Scripts.SceneScripts
{
    public class ChangePassword : MonoBehaviour
    {
        [SerializeField] private TMP_InputField currentpasswordtext;
        [SerializeField] private TMP_InputField newpasswordtext;
        [SerializeField] private TextMeshProUGUI infotext;
         private Sprite passwordhideicon;
         private Sprite passwordshowicon;
        [SerializeField] private Button btnContinue;
        [SerializeField] private Button btnBack;
        [SerializeField] private Image eye;
        [SerializeField] private GameObject loadingpanel;
        private FirebaseAuth auth;

        private void Awake()
        {
            auth = FirebaseAuth.DefaultInstance;
            passwordhideicon = Resources.Load<Sprite>("Images/Icons/passwordhideicon");
            passwordshowicon= Resources.Load<Sprite>("Images/Icons/passwordshowicon");
        }


        public void Back() => SceneManager.LoadScene("Settings");

        public void tg_Eye()
        {
            if (newpasswordtext.inputType == TMP_InputField.InputType.Password)
            {
                newpasswordtext.inputType = TMP_InputField.InputType.Standard;
                eye.sprite = passwordhideicon;
            }
            else if (newpasswordtext.inputType == TMP_InputField.InputType.Standard)
            {
                newpasswordtext.inputType = TMP_InputField.InputType.Password;
                eye.sprite = passwordshowicon;
            }
            newpasswordtext.Select();
            newpasswordtext.ActivateInputField();
        }
        public void Continue()
        {
            Utilities.RunWithLoadingAsync(loadingpanel,async () =>
            {
                btnContinue.interactable = false;
                btnBack.interactable = false;
                infotext.text = "";

                var newpassword = newpasswordtext.text;
                var currentpassword = currentpasswordtext.text;
                //field check
                if (string.IsNullOrEmpty(newpassword) || string.IsNullOrEmpty(currentpassword))
                {
                    ShowInfoNotification("Please fill all fields.", 1.5f);
                    btnContinue.interactable = true;
                    btnBack.interactable = true;
                    return;
                }
                if (newpassword == currentpassword)
                {
                    ShowInfoNotification("Please enter a different password than your current one!", 3f);
                    btnContinue.interactable = true;
                    btnBack.interactable = true;
                    return;
                }
                if (currentpassword != PlayerPrefs.GetString("password"))
                {
                    ShowInfoNotification("Current password is wrong!", 2f);
                    btnContinue.interactable = true;
                    btnBack.interactable = true;
                    return;
                }
                if (newpassword.Length < 6 || newpassword.Length > 20)
                {
                    infotext.text = "Password must be 6-20 characters.";
                    btnContinue.interactable = true;
                    btnBack.interactable = true;
                    return;
                }
                if (!newpassword.All(char.IsDigit))
                {
                    infotext.text = "Password must consist of digits.";
                    btnContinue.interactable = true;
                    btnBack.interactable = true;
                    return;
                }

                //connection check
                else if (Application.internetReachability == NetworkReachability.NotReachable)
                {
                    ShowInfoNotification("Please connect the network and then try again.", 2.5f);
                    btnContinue.interactable = true;
                    btnBack.interactable = true;
                    return;
                }
                else
                {
                    infotext.text = "Changing password...";
                    try
                    {
                        var credential = EmailAuthProvider.GetCredential(auth.CurrentUser.Email, currentpassword);

                        await auth.CurrentUser.ReauthenticateAsync(credential);
                        await auth.CurrentUser.UpdatePasswordAsync(newpassword);
                        ShowInfoNotification("Password changed successfully!", 3f);
                        PlayerPrefs.SetString("password", newpassword);
                        btnContinue.interactable = true;
                        btnBack.interactable = true;
                    }
                    //email password check
                    catch (FirebaseException)
                    {
                        ShowInfoNotification("Change password failed.");                        
                        btnContinue.interactable = true;
                        btnBack.interactable = true;
                    }
                    //general check
                    catch (Exception)
                    {
                        ShowInfoNotification("Change password failed.");

                        btnContinue.interactable = true;
                        btnBack.interactable = true;
                    }
                }
            });

        }
        private void ShowInfoNotification(string message, float time = 1f)
        {
            infotext.gameObject.SetActive(true);
            infotext.text = message;
            StartCoroutine(WaitAndProceed(() =>
            {
                infotext.gameObject.SetActive(false);
            }, time));
        }
        IEnumerator WaitAndProceed(Action action, float time = 1f)
        {
            yield return new WaitForSeconds(time);
            action.Invoke();
        }
    }
}
