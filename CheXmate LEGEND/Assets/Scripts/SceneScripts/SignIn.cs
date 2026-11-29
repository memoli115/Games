using Assets.Scripts;
using Firebase;
using Firebase.Auth;
using Firebase.Firestore;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SignIn : MonoBehaviour
{
    [SerializeField] private TMP_InputField emailtext;
    [SerializeField] private TMP_InputField passwordtext;
    [SerializeField] private TextMeshProUGUI infotext;
    private Sprite passwordhideicon;
    private Sprite passwordshowicon;
    [SerializeField] private Button btnContinue;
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
        Utilities.RunWithLoadingAsync(loadingpanel,async () =>
        {
            btnContinue.interactable = false;
            infotext.text = "";
            var email = emailtext.text;
            var password = passwordtext.text;
            if (string.IsNullOrEmpty(emailtext.text) || string.IsNullOrEmpty(passwordtext.text))
            {
                infotext.text = "Please fill all fields.";
                btnContinue.interactable = true;
            }
            else if (password.Length < 6 || passwordtext.text.Length > 20)
            {
                infotext.text = "Password must be 6-20 characters.";
                btnContinue.interactable = true;
            }
            else if (!password.All(char.IsDigit))
            {
                infotext.text = "Password must consist of digits.";
                btnContinue.interactable = true;
            }


            else
            {
                infotext.text = "Account creating...";

                try
                {
                    await auth.CreateUserWithEmailAndPasswordAsync(email, password);
                    PlayerPrefs.SetString("email", email);
                    PlayerPrefs.SetString("password", password);
                    PlayerPrefs.Save();
                    SceneManager.LoadScene("CreateAccount");
                }
                catch (FirebaseException fe)
                {
                    var code = (AuthError)fe.ErrorCode;
                    switch (code)
                    {
                        case AuthError.EmailAlreadyInUse: infotext.text = "This email is already registered. Try log in."; break;
                        case AuthError.InvalidEmail: infotext.text = "Invalid email format."; break;
                        case AuthError.UnverifiedEmail: infotext.text = "Unveryfied email format."; break;
                        default: infotext.text = "Account creation failed."; break;
                    }
                    btnContinue.interactable = true;
                }
            }
        });

    }
}
