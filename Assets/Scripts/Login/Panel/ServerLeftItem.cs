using UnityEngine;
using UnityEngine.UI;

public class ServerLeftItem : MonoBehaviour
{
    //按钮
    public Button btnSelf;
    //显示的区间内容
    public Text txtInfo;

    //区间范围
    private int beginIndex;
    private int endIndex;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        btnSelf.onClick.AddListener(() =>
        {
            //通知选服面板 改变右侧的区间内容
            ChooseServerPanel panel = UIManager.Instance.getPanel<ChooseServerPanel>();
            panel.UpdatePanel(beginIndex, endIndex);
        });
    }

    public void InitInfo(int beginIndex, int endIndex)
    {
        //记录区间范围
        this.beginIndex = beginIndex;
        this.endIndex = endIndex;

        //显示区间内容
        txtInfo.text = beginIndex + " - " + endIndex + "区";
    }
}
