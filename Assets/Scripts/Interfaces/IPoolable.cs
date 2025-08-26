public interface IPoolable
{
    void OnReturnToPool();
    void OnGetFromPool();
}