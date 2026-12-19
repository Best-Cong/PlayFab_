using PlayFab;
using PlayFab.ClientModels;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayFabDirectAuth : MonoBehaviour
{
    [Header("2 InputFields dùng chung")]
    [SerializeField] private InputField emailInput;
    [SerializeField] private InputField passwordInput;

    [Header("3 Nút bấm luôn hiển thị")]
    [SerializeField] private Button loginButton;
    [SerializeField] private Button registerButton;
    [SerializeField] private Button forgotPasswordButton;

    [Header("Thông báo & Cấu hình")]
    [SerializeField] private Text statusText;
    [SerializeField] private string nextSceneName = "";
    [SerializeField] private string emailTemplateId = "";

    public static string CurrentPlayFabId { get; private set; }
    public static string CurrentSessionTicket { get; private set; }

    private void Start()
    {
        PlayFabSettings.staticSettings.TitleId = "121560";
        emailInput.text = "thecong3939@gmail.com";
        passwordInput.text = "anhemminh11";
        if (string.IsNullOrEmpty(PlayFabSettings.staticSettings.TitleId))
        {
            SetStatus("Lỗi cấu hình: Chưa nhập Title ID cho PlayFab.");
        }

        if (loginButton != null)
        {
            loginButton.onClick.RemoveAllListeners();
            loginButton.onClick.AddListener(OnLoginClicked);
        }

        if (registerButton != null)
        {
            registerButton.onClick.RemoveAllListeners();
            registerButton.onClick.AddListener(OnRegisterClicked);
        }

        if (forgotPasswordButton != null)
        {
            forgotPasswordButton.onClick.RemoveAllListeners();
            forgotPasswordButton.onClick.AddListener(OnForgotPasswordClicked);
        }

        SetStatus("");
    }

    // 1. Nút Đăng nhập: Kiểm tra tài khoản -> đúng thì vào, chưa có thì báo bấm Đăng ký
    public void OnLoginClicked()
    {
        string email = emailInput != null ? emailInput.text.Trim() : "";
        string password = passwordInput != null ? passwordInput.text : "";

        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            SetStatus("Vui lòng nhập đầy đủ Email và Mật khẩu.");
            return;
        }

        SetButtonsInteractable(false);
        SetStatus("Đang kiểm tra tài khoản...");

        var request = new LoginWithEmailAddressRequest
        {
            Email = email,
            Password = password,
            InfoRequestParameters = new GetPlayerCombinedInfoRequestParams
            {
                GetPlayerProfile = true
            }
        };

        PlayFabClientAPI.LoginWithEmailAddress(request, OnLoginSuccess, OnError);
    }

    // 2. Nút Đăng ký: Tạo tài khoản trực tiếp từ Email & Password đang nhập
    public void OnRegisterClicked()
    {
        string email = emailInput != null ? emailInput.text.Trim() : "";
        string password = passwordInput != null ? passwordInput.text : "";

        if (string.IsNullOrEmpty(email) || !email.Contains("@"))
        {
            SetStatus("Vui lòng nhập email hợp lệ để đăng ký.");
            return;
        }

        if (password.Length < 6)
        {
            SetStatus("Mật khẩu phải có ít nhất 6 ký tự.");
            return;
        }

        SetButtonsInteractable(false);
        SetStatus("Đang tạo tài khoản...");

        var request = new RegisterPlayFabUserRequest
        {
            Email = email,
            Password = password,
            RequireBothUsernameAndEmail = false
        };

        PlayFabClientAPI.RegisterPlayFabUser(request, OnRegisterSuccess, OnError);
    }

    // 3. Nút Quên mật khẩu: Chỉ cần ô Email có dữ liệu
    public void OnForgotPasswordClicked()
    {
        string email = emailInput != null ? emailInput.text.Trim() : "";

        if (string.IsNullOrEmpty(email) || !email.Contains("@"))
        {
            SetStatus("Vui lòng nhập Email của bạn vào ô Email rồi bấm Quên mật khẩu.");
            return;
        }

        SetButtonsInteractable(false);
        SetStatus("Đang gửi email đặt lại mật khẩu...");

        var request = new SendAccountRecoveryEmailRequest
        {
            Email = email,
            TitleId = PlayFabSettings.staticSettings.TitleId
        };

        if (!string.IsNullOrEmpty(emailTemplateId))
        {
            request.EmailTemplateId = emailTemplateId;
        }

        PlayFabClientAPI.SendAccountRecoveryEmail(request, OnRecoveryEmailSent, OnError);
    }

    private void OnLoginSuccess(LoginResult result)
    {
        SetButtonsInteractable(true);
        CurrentPlayFabId = result.PlayFabId;
        CurrentSessionTicket = result.SessionTicket;

        Debug.Log($"[PlayFab] Đăng nhập thành công! PlayFabId: {result.PlayFabId}");
        SetStatus("Đăng nhập thành công!");

        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }

    private void OnRegisterSuccess(RegisterPlayFabUserResult result)
    {
        SetButtonsInteractable(true);
        CurrentPlayFabId = result.PlayFabId;
        CurrentSessionTicket = result.SessionTicket;

        Debug.Log($"[PlayFab] Đăng ký thành công! PlayFabId: {result.PlayFabId}");
        SetStatus("Tạo tài khoản thành công! Bạn có thể bấm Đăng nhập ngay.");
    }

    private void OnRecoveryEmailSent(SendAccountRecoveryEmailResult result)
    {
        SetButtonsInteractable(true);
        Debug.Log("[PlayFab] Đã gửi email khôi phục mật khẩu.");
        SetStatus("Đã gửi link đặt lại mật khẩu về email (kiểm tra cả mục Spam).");
    }

    private void OnError(PlayFabError error)
    {
        SetButtonsInteractable(true);
        Debug.LogError($"[PlayFab Error] {error.Error}: {error.GenerateErrorReport()}");

        switch (error.Error)
        {
            case PlayFabErrorCode.AccountNotFound:
                SetStatus("Không có tài khoản này. Hãy bấm nút Đăng ký để tạo tài khoản.");
                break;
            case PlayFabErrorCode.InvalidEmailOrPassword:
                SetStatus("Sai mật khẩu hoặc email không đúng.");
                break;
            case PlayFabErrorCode.EmailAddressNotAvailable:
                SetStatus("Email này đã có tài khoản. Hãy bấm Đăng nhập.");
                break;
            case PlayFabErrorCode.InvalidParams:
                SetStatus("Email không hợp lệ hoặc mật khẩu dưới 6 ký tự.");
                break;
            default:
                SetStatus($"Lỗi: {error.ErrorMessage}");
                break;
        }
    }

    private void SetButtonsInteractable(bool interactable)
    {
        if (loginButton != null) loginButton.interactable = interactable;
        if (registerButton != null) registerButton.interactable = interactable;
        if (forgotPasswordButton != null) forgotPasswordButton.interactable = interactable;
    }

    private void SetStatus(string message)
    {
        if (statusText != null)
        {
            statusText.text = message;
        }
    }
}