using UnityEngine;

namespace NOEMA.Presentation
{
    /// <summary>战斗场景美术及摆放参数，不影响战斗规则。</summary>
    [CreateAssetMenu(menuName="NOEMA/Background Art Profile")]
    public sealed class BackgroundArtProfile : ScriptableObject
    {
        [Tooltip("战斗远景")] public Texture2D background;
        [Tooltip("前景装饰")] public Texture2D foreground;
        [Tooltip("敌人三格图集")] public Texture2D enemyAtlas;
        [Tooltip("远景世界位置")] public Vector3 position=new Vector3(4,-1.1f,34);
        [Tooltip("远景世界高度"),Min(.01f)] public float height=35;
    }
}
