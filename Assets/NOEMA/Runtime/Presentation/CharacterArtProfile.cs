using UnityEngine;

namespace NOEMA.Presentation
{
    /// <summary>机体美术配置，与机体战斗数据独立。</summary>
    [CreateAssetMenu(menuName="NOEMA/Character Art Profile")]
    public sealed class CharacterArtProfile : ScriptableObject
    {
        [Tooltip("机体稳定ID，例如 REI-07")] public string frameId;
        [Tooltip("主界面立绘")] public Texture2D home;
        [Tooltip("战斗立绘")] public Texture2D battle;
        [Tooltip("头像")] public Texture2D portrait;
        [Tooltip("战斗立绘世界高度，单位米；0使用默认值"),Min(0)] public float battleHeight;
        [Tooltip("战斗立绘局部偏移，单位米")] public Vector3 battleOffset;
    }
}
