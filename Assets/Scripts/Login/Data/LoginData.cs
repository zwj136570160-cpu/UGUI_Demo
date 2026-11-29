using UnityEngine;

/// <summary>
/// 登陆界面需要的玩家操作相关数据
/// </summary>
public class LoginData
{
    //用户名
    public string userName;
    //密码
    public string passWord;

    //是否记住密码
    public bool remeberPw;
    //是否自动登陆
    public bool autoLogin;

    //服务器相关
    //-1代表没有选择过服务器
    public int frontServerID = -1;
}
