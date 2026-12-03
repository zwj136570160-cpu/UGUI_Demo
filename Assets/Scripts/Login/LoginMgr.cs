using System.Collections.Generic;
using UnityEngine;

public class LoginMgr
{
    private static LoginMgr instance = new LoginMgr();
    public static LoginMgr Instance => instance;

    //静态变量，不要在外面去new
    private LoginData loginData;
    //公共属性 方便外面获取
    public LoginData LoginData => loginData;

    //注册数据
    private RegisterData registerData;
    public RegisterData RegisterData => registerData;

    //所有服务器数据
    private List<ServerInfo> serverData;
    public List<ServerInfo> ServerData => serverData;

    private LoginMgr()
    {
        //直接通过Json管理器 来读取对应数据
        loginData = JsonMgr.Instance.LoadData<LoginData>("LoginData");

        //读取注册数据
        registerData = JsonMgr.Instance.LoadData<RegisterData>("RegisterData");

        //读取服务器数据
        serverData = JsonMgr.Instance.LoadData<List<ServerInfo>>("ServerInfo");
    }

    #region 登陆数据
    //存储数据相关
    public void SaveLoginData()
    {
        JsonMgr.Instance.SaveData(loginData, "LoginData");
    }

    /// <summary>
    /// 注册成功后 清理登录数据
    /// </summary>
    public void ClearLoginData()
    {
        loginData.remeberPw = false;
        loginData.autoLogin = false;
        loginData.frontServerID = 0;
    }
    #endregion

    #region 注册数据
    //存储注册数据
    public void SaveRegisterData()
    {
        JsonMgr.Instance.SaveData(registerData, "RegisterData");
    }
    //注册方法
    public bool RegisterUser(string userName, string passWord)
    {
        //判断是否已经存在
        if (registerData.registerInfo.ContainsKey(userName))
        {
            return false;
        }
        //如果不存在 证明可以注册
        //存储新用户名和密码
        registerData.registerInfo.Add(userName, passWord);
        //本地存储
        SaveRegisterData();

        //注册成功
        return true;
    }

    //验证用户名、密码是否合法
    public bool CheckInfo(string userNmae, string passWord)
    {
        if (registerData.registerInfo.ContainsKey(userNmae))
        {
            //如果密码相同，证明 验证成功
            if (registerData.registerInfo[userNmae] == passWord)
            {
                return true;
            }
        }
        //用户名和密码不合法
        return false;
    }
    #endregion
}
