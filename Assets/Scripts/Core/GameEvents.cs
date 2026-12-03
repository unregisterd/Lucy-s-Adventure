/// <summary>
/// 所有事件名的常量定义，避免字符串拼写错误。
/// </summary>
public static class GameEvents
{
    public const string ItemAdded      = "ItemAdded";
    public const string ItemRemoved       = "ItemRemoved";
    public const string DoorOpened        = "DoorOpened";
    public const string DoorClosed        = "DoorClosed";
    public const string PlayerDied        = "PlayerDied";
    public const string CheckpointReached = "CheckpointReached";
    public const string InteractableEnter = "InteractableEnter";  // 进入可交互范围
    public const string InteractableExit  = "InteractableExit";   // 离开可交互范围
    public const string DialogueStarted = "DialogueStarted";
    public const string DialogueEnded = "DialogueEnded";
    public const string QuestStarted = "QuestStarted";
    public const string QuestStateChanged = "QuestStateChanged";
    public const string QuestCompleted = "QuestCompleted";
    public const string FireWeapon = "FireWeapon"; // 开火事件
    public const string ReloadBullets = "ReloadBullets"; // 装弹事件
    public const string InArmedState = "InArmedState"; // 处于持枪状态
    public const string WeaponArmedChanged = "WeaponArmedChanged"; // 武器状态改变
    public const string AmmoChanged = "AmmoChanged"; // 刷新当前弹匣子弹数量
    public const string WeaponPutBack = "WeaponPutBack"; // 卸下武器
    public const string EnemyGetHit = "EnemyGetHit"; // 敌人受伤事件
    public const string PlayEnemyGetHitAnim = "PlayEnemyGetHitAnim"; // 播放敌人受击动画
    public const string PlayEnemyStunnedAnim = "PlayEnemyStunnedAnim"; // 播放敌人眩晕动画
    public const string PlayEnemyDeadAnim = "PlayEnemyDeadAnim"; // 播放敌人死亡动画
}