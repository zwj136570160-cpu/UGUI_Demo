using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ServerPanel : BasePanel
{
    public Button btnChange;
    public Button btnStart;
    public Button btnBack;

    public Text txtName;

    public override void Init()
    {
        btnBack.onClick.AddListener(() =>
        {
            //避免自动登录时，返回登录面板时，自动登录的选项还在
            if (LoginMgr.Instance.LoginData.autoLogin)
                LoginMgr.Instance.LoginData.autoLogin = false;
            //显示登录面板
            UIManager.Instance.ShowPanel<LoginPanel>();
            //隐藏自己
            UIManager.Instance.HidePanel<ServerPanel>();

            
        });

        btnStart.onClick.AddListener(() =>
        {
            //进入游戏
            //存储数据 为了存储当前选择的服务器ID
            LoginMgr.Instance.SaveLoginData();

            //由于过场景 Canvas不会被移除， 所以下面的面板应该也要隐藏
            UIManager.Instance.HidePanel<ServerPanel>();
            //隐藏登录背景面板
            UIManager.Instance.HidePanel<LoginBKPanel>();
            //切场景
            SceneManager.LoadScene("GameScene");
        });

        btnChange.onClick.AddListener(() =>
        {
            //显示服务器列表面板
            UIManager.Instance.ShowPanel<ChooseServerPanel>();
            //隐藏自己
            UIManager.Instance.HidePanel<ServerPanel>();
        });
    }

    public override void ShowMe()
    {
        base.ShowMe();
        //显示自己的时候 更新 当前选择的服务器名字
        //通过记录上一次登录的服务器ID 来更新内容
        
        int id = LoginMgr.Instance.LoginData.frontServerID;
        if (id <= 0)
        {
            txtName.text = "无选择";
        }
        else
        {
            ServerInfo info = LoginMgr.Instance.ServerData[id - 1];
            txtName.text = info.id + "区  " + info.name;
        }
    }
}
