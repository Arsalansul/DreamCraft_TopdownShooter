public interface IWeapon
{
    int BulletsCount { get; }
    bool CanFire { get; }
    float FireRate { get; }
    IBullet Bullet { get; }
    void Fire();
}