using UnityEngine;
using UnityEngine.UI;

public class RegisterPanel : BasePanel
{
    //确定和取消按钮
    public Button btnCancel;
    public Button btnSure;

    //账号密码输入框
    public InputField inputUN;
    public InputField inputPW;


    public override void Init()
    {
        btnCancel.onClick.AddListener(() =>
        {
            //隐藏自己
            UIManager.Instance.HidePanel<RegisterPanel>();
            //显示登陆面板
            UIManager.Instance.ShowPanel<LoginPanel>();
        });

        btnSure.onClick.AddListener(() =>
        {
            //判断输入的账号密码是否正确
            if (inputPW.text.Length <= 6 || inputUN.text.Length <= 6)
            {
                //提示不合法
                TipPanel panel = UIManager.Instance.ShowPanel<TipPanel>();
                //改变提示面板上提示的内容
                panel.ChangeInfo("账号和密码都必须大于6位");
            }

            //注册账号密码
            else if (LoginMgr.Instance.RegisterUser(inputUN.text, inputPW.text))
            {
                //清理登录数据 用于新注册账号的数据 避免残留数据影响新注册账号的使用
                LoginMgr.Instance.ClearLoginData();

                //注册成功
                //显示登陆面板
                LoginPanel loginPanel = UIManager.Instance.ShowPanel<LoginPanel>();
                //更新登陆面板上的用户名和密码
                loginPanel.SetInfo(inputUN.text, inputPW.text);

                

                //隐藏自己
                UIManager.Instance.HidePanel<RegisterPanel>();
            }
            else
            {
                //注册失败
                //提示用户名称已存在
                TipPanel tipPanel = UIManager.Instance.ShowPanel<TipPanel>();
                //改变提示内容
                tipPanel.ChangeInfo("用户名已存在");

                //方便重新输入
                inputUN.text = null;
                inputPW.text = null;
            }
        });
    }
}
