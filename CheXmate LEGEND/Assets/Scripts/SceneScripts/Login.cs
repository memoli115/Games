using Assets.Scripts;
using Firebase;
using Firebase.Auth;
using Firebase.Extensions;
using Firebase.Firestore;
using Photon.Pun;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Login : MonoBehaviour
{
    [SerializeField] private TMP_InputField emailtext;
    [SerializeField] private TMP_InputField passwordtext;
    [SerializeField] private TextMeshProUGUI infotext;
    private Sprite passwordhideicon;
    private Sprite passwordshowicon;
    [SerializeField] private Button btnContinue;
    [SerializeField] private Button btnBack;
    [SerializeField] private Image eye;
    [SerializeField] private GameObject loadingpanel;
    private FirebaseAuth auth;
    private FirebaseFirestore db;

    private void Awake()
    {
        auth = FirebaseAuth.DefaultInstance;
        db = FirebaseFirestore.DefaultInstance;
        passwordhideicon = Resources.Load<Sprite>("Images/Icons/passwordhideicon");
        passwordshowicon = Resources.Load<Sprite>("Images/Icons/passwordshowicon");
    }
    void Start()
    {
        var pp_email = PlayerPrefs.GetString("email");
        if (!string.IsNullOrEmpty(pp_email)) emailtext.text = pp_email;
    }

    public void Back() => SceneManager.LoadScene("StartScreen");

    public void tg_Eye()
    {
        if (passwordtext.inputType == TMP_InputField.InputType.Password)
        {
            passwordtext.inputType = TMP_InputField.InputType.Standard;
            eye.sprite = passwordhideicon;
        }
        else if (passwordtext.inputType == TMP_InputField.InputType.Standard)
        {
            passwordtext.inputType = TMP_InputField.InputType.Password;
            eye.sprite = passwordshowicon;
        }
        passwordtext.Select();
        passwordtext.ActivateInputField();
    }

    public void Continue()
    {
        //if (!Utilities.ConnectionCheck(connectionpanel)) return;
        Utilities.RunWithLoadingAsync(loadingpanel,async () =>
        {
            btnContinue.interactable = false;
            infotext.text = "";

            var email = emailtext.text;
            var password = passwordtext.text;
            //field check
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                infotext.text = "Please fill all fields.";
                btnContinue.interactable = true;
            }
            //connection check
            else if (Application.internetReachability == NetworkReachability.NotReachable)
            {
                infotext.text = "Please connect the network and then try again.";
                btnContinue.interactable = true;
            }
            else
            {
                infotext.text = "Logging into your account...";
                btnBack.interactable = false;
                try
                {
                    
                    await auth.SignInWithEmailAndPasswordAsync(email, password).ContinueWithOnMainThread(async t =>
                    {
                        if (t.IsCanceled || t.IsFaulted)
                        {
                            infotext.text = "Logging is faulted! Please check email/password and make sure to verify your email.";
                            btnContinue.interactable = true;
                            btnBack.interactable= true;
                            return;
                        }
                        else if (auth.CurrentUser == null)
                        {

                            infotext.text = "Current user null!";
                            btnContinue.interactable = true;
                            btnBack.interactable = true;
                            return;
                        }
                        else if (auth.CurrentUser.UserId == null)
                        {

                            infotext.text = "Current user. User id null!";
                            btnContinue.interactable = true;
                            btnBack.interactable = true;
                            return;
                        }
                        else
                        {
                            await auth.CurrentUser.ReloadAsync();
                            if (!auth.CurrentUser.IsEmailVerified)
                            {
                                infotext.text = "Please verify your email first!";
                                auth.SignOut();
                                btnContinue.interactable = true;
                                btnBack.interactable = true;
                                return;
                            }
                            var soundtrackloaded = PlayerPrefs.GetInt("soundtrackloaded");
                            PlayerPrefs.DeleteAll();
                            PlayerPrefs.SetInt("soundtrackloaded", soundtrackloaded);
                            PlayerPrefs.SetString("email", email);
                            PlayerPrefs.SetString("password", password);
                            PlayerPrefs.Save();
                            infotext.text = "Logged in successfully.";
                            var docref = db.Collection("users").Document(auth.CurrentUser.UserId);
                            var ss = await docref.GetSnapshotAsync();
                            if (!ss.Exists)
                                SceneManager.LoadScene("CreateAccount");
                            else   
                            {
                                PlayerPrefs.SetString("username", ss.GetValue<string>("Username"));
                                PlayerPrefs.SetString("avatarname", ss.GetValue<string>("AvatarName"));
                                PlayerPrefs.SetInt("ranknumber", ss.GetValue<int>("RankNumber"));
                                await docref.UpdateAsync("ActiveDeviceId", SystemInfo.deviceUniqueIdentifier);
                                SceneManager.LoadScene("MainMenu"); 
                            }
                        }
                    }
                    );

                }
                //email password check
                catch (FirebaseException)
                {
                    infotext.text = "Login failed. Please check email and password.";
                    btnContinue.interactable = true;
                    btnBack.interactable = true;
                }
                //general check
                catch (Exception)
                {
                    infotext.text = "Login failed.";
                    btnContinue.interactable = true;
                    btnBack.interactable = true;
                }
            }
        });

    }
}
