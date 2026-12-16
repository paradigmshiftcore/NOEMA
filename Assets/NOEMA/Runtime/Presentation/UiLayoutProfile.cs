using UnityEngine;

namespace NOEMA.Presentation
{
    /// <summary>原型界面布局参数，与游戏规则独立。</summary>
    [CreateAssetMenu(menuName="NOEMA/UI Layout Profile")]
    public sealed class UiLayoutProfile : ScriptableObject
    {
        [Tooltip("主界面角色立绘区域，1280×720设计坐标")] public Rect homePortrait=new Rect(285,10,692,786);
        [Tooltip("主界面菜单首项区域")] public Rect homeMenu=new Rect(1000,174,220,55);
        [Tooltip("菜单行距"),Min(1)] public float menuStep=65;
        [Tooltip("战斗暂停按钮区域")] public Rect pauseButton=new Rect(8,8,56,56);
    }
}
