using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Windows;

public class LoginPanel : BasePanel
{
    //注册按钮
    public Button btnRegister;
    //确定登陆按钮
    public Button btnSure;

    //账户名输入框
    public InputField inputUN;
    //密码输入框
    public InputField inputPW;

    //记住密码多选框
    public Toggle togPW;
    //自动登陆多选框
    public Toggle togAuto;

    public override void Init()
    {
        //点击注册
        btnRegister.onClick.AddListener(() =>
        {
            //显示注册面板
            UIManager.Instance.ShowPanel<RegisterPanel>();

            //隐藏自己
            UIManager.Instance.HidePanel<LoginPanel>();
        });

        //点击登陆
        btnSure.onClick.AddListener(() =>
        {
            //点击登陆后 要验证用户名密码 是否正确
            //判断是否合法
            if (inputPW.text.Length <= 6 || inputUN.text.Length <= 6)
            {
                //提示不合法
                TipPanel panel = UIManager.Instance.ShowPanel<TipPanel>();
                //改变提示面板上提示的内容
                panel.ChangeInfo("账号和密码都必须大于6位");
            }

            //验证用户名和密码是否通过
            if (LoginMgr.Instance.CheckInfo(inputUN.text, inputPW.text))
            {
                //登录成功

                //记录数据
                LoginMgr.Instance.LoginData.userName = inputUN.text;
                LoginMgr.Instance.LoginData.passWord = inputPW.text;
                LoginMgr.Instance.LoginData.remeberPw = togPW.isOn;
                LoginMgr.Instance.LoginData.autoLogin = togAuto.isOn;
                LoginMgr.Instance.SaveLoginData();

                //根据服务器信息来进行判断显示哪个面板
                if (LoginMgr.Instance.LoginData.frontServerID <= 0)
                {
                    //如果从来没选择过服务器，ID为-1时，需要直接打开选服面板
                    UIManager.Instance.ShowPanel<ChooseServerPanel>();
                }
                else
                {
                    //打开服务器面板
                    UIManager.Instance.ShowPanel<ServerPanel>();
                }

                //隐藏自己
                UIManager.Instance.HidePanel<LoginPanel>();
            }
            else
            {
                //登录失败
                UIManager.Instance.ShowPanel<TipPanel>().ChangeInfo("账号或密码错误");
            }
        });

        //点击记住密码
        togPW.onValueChanged.AddListener((isOn) =>
        {
            //当取消记住密码时，如果自动登陆被选中了，应该要取消自动登陆
            if (!isOn)
            {
                togAuto.isOn = false;
            }
        });

        //点击自动登陆
        togAuto.onValueChanged.AddListener((isOn) =>
        {
            //当选中自动登陆时，如果记住密码没有被选中，应该要选中
            if(isOn)
            {
                togPW.isOn = true;
            }
        });
    }

    public override void ShowMe()
    {
        base.ShowMe();
        //显示自己时 根据数据 更新面板上的内容

        //得到数据
        LoginData loginData = LoginMgr.Instance.LoginData;

        //初始化面板显示
        togPW.isOn = loginData.remeberPw;
        togAuto.isOn = loginData.autoLogin;

        //更新账号密码
        inputUN.text = loginData.userName;
        if (togPW.isOn)
            inputPW.text = loginData.passWord;

        //自动登陆逻辑
        if(togAuto.isOn)
        {
            //自动验证账号密码相关
            //验证用户名和密码是否通过
            if (LoginMgr.Instance.CheckInfo(inputUN.text, inputPW.text))
            {
                //根据服务器信息来进行判断显示哪个面板
                if (LoginMgr.Instance.LoginData.frontServerID <= 0)
                {
                    //如果从来没选择过服务器，ID为-1时，需要直接打开选服面板
                    UIManager.Instance.ShowPanel<ChooseServerPanel>();
                }
                else
                {
                    //打开服务器面板
                    UIManager.Instance.ShowPanel<ServerPanel>();
                }

                //隐藏自己
                UIManager.Instance.HidePanel<LoginPanel>(false);
            }
            else
            {
                TipPanel panel = UIManager.Instance.ShowPanel<TipPanel>();
                panel.ChangeInfo("账号或密码错误");
            }
        }
    }

    /// <summary>
    /// 提供给外部快捷设置用户名和密码的方法
    /// </summary>
    /// <param name="userName"></param>
    /// <param name="passWord"></param>
    public void SetInfo(string userName, string passWord)
    {
        inputUN.text = userName;
        inputPW.text = passWord;
    }
}
