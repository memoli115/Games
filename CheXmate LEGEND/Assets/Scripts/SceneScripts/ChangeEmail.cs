using Firebase;
using Firebase.Auth;
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Assets.Scripts.SceneScripts
{
    public class ChangeEmail : MonoBehaviour
    {

        [SerializeField] private TMP_InputField newemailtext;
        [SerializeField] private TMP_InputField currentpasswordtext;
        [SerializeField] private TextMeshProUGUI infotext;
        private Sprite passwordhideicon;
        private Sprite passwordshowicon;
        [SerializeField] private Button btnContinue;
        [SerializeField] private Button btnBack;
        [SerializeField] private GameObject emailinfopanel;
        [SerializeField] private Image eye;
        [SerializeField] private GameObject loadingpanel;
        private FirebaseAuth auth;

        private void Awake()
        {
            auth = FirebaseAuth.DefaultInstance;
            passwordhideicon = Resources.Load<Sprite>("Images/Icons/passwordhideicon");
            passwordshowicon = Resources.Load<Sprite>("Images/Icons/passwordshowicon");
        }


        public void Back() => SceneManager.LoadScene("Settings");

        public void tg_Eye()
        {
            if (currentpasswordtext.inputType == TMP_InputField.InputType.Password)
            {
                currentpasswordtext.inputType = TMP_InputField.InputType.Standard;
                eye.sprite = passwordhideicon;
            }
            else if (currentpasswordtext.inputType == TMP_InputField.InputType.Standard)
            {
                currentpasswordtext.inputType = TMP_InputField.InputType.Password;
                eye.sprite = passwordshowicon;
            }
            currentpasswordtext.Select();
            currentpasswordtext.ActivateInputField();
        }
        public void Tg_EmailInfo()
        {
            emailinfopanel.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = PlayerPrefs.GetString("email");
            emailinfopanel.SetActive(!emailinfopanel.activeSelf);
        }
        public void Continue()
        {
            Utilities.RunWithLoadingAsync(loadingpanel,async () =>
            {
                btnContinue.interactable = false;
                btnBack.interactable = false;
                infotext.text = "";

                var newemail = newemailtext.text;
                var currentemail = PlayerPrefs.GetString("email");
                var currentpassword = currentpasswordtext.text;
                //field check
                if (string.IsNullOrEmpty(newemail) || string.IsNullOrEmpty(currentpassword))
                {
                    ShowInfoNotification("Please fill all fields.", 1.5f);
                    btnContinue.interactable = true;
                    btnBack.interactable = true;
                    return;
                }
                if (newemail == currentemail)
                {
                    ShowInfoNotification("Please enter a different email than your current one!", 3f);
                    btnContinue.interactable = true;
                    btnBack.interactable = true;
                    return;
                }
                if (currentpassword != PlayerPrefs.GetString("password"))
                {
                    ShowInfoNotification("Wrong password!", 2f);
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
                    infotext.text = "Changing email...";
                    try
                    {
                        await auth.CurrentUser.SendEmailVerificationBeforeUpdatingEmailAsync(newemail);
                        //throw new FirebaseException();
                        //await auth.CurrentUser.SendEmailVerificationAsync();
                        ShowInfoNotification("Email changed successfully. Redirecting to login page...", 3f);
                        PlayerPrefs.DeleteKey("email");
                        PlayerPrefs.DeleteKey("password");
                        PlayerPrefs.Save();
                        auth.SignOut();
                        StartCoroutine(WaitAndProceed(() =>
                        {
                            SceneManager.LoadScene("Login");
                        }, 3f));

                    }
                    //email password check
                    catch (FirebaseException fe)
                    {
                        var code = (AuthError)fe.ErrorCode;
                        switch (code)
                        {
                            case AuthError.InvalidEmail: ShowInfoNotification("Invalid email format."); break;
                            case AuthError.UnverifiedEmail: ShowInfoNotification("Unveryfied email format."); break;
                            default: ShowInfoNotification("Change email failed."); break;
                        }

                        foreach (var item in auth.CurrentUser.ProviderData) Debug.Log(item.ProviderId);
                        Debug.Log(typeof(Firebase.Auth.FirebaseUser).Assembly.FullName);
                        Debug.Log($"Code: {(AuthError)fe.ErrorCode}");
                        Debug.Log(fe.Message);
                        btnContinue.interactable = true;
                        btnBack.interactable = true;
                    }
                    //general check
                    catch (Exception ex)
                    {
                        ShowInfoNotification("Change email failed.");

                        Debug.Log(ex.Message);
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
