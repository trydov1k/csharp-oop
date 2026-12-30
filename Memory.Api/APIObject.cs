namespace Memory.API;

public class APIObject : IDisposable
{
    private readonly HashSet<int> _ids = [];

    public APIObject(int id)
    {
        MagicAPI.Allocate(id);
        _ids.Add(id);
    }

    public void Dispose()
    {
        if (_ids.Count == 0)
            return;

        foreach (var id in _ids)
        {
            MagicAPI.Free(id);
            _ids.Remove(id);
        }
    }

    ~APIObject()
    {
        Dispose();
    }
}