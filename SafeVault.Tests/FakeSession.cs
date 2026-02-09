using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

public class FakeSession : ISession
{
    private readonly Dictionary<string, byte[]> _sessionStorage = new();

    public IEnumerable<string> Keys => _sessionStorage.Keys;

    public string Id => "FakeSessionId";

    public bool IsAvailable => true;

    public void Clear() => _sessionStorage.Clear();

    public void Remove(string key) => _sessionStorage.Remove(key);

    public void Set(string key, byte[] value) => _sessionStorage[key] = value;

    public bool TryGetValue(string key, out byte[] value) =>
        _sessionStorage.TryGetValue(key, out value);

    // Required async methods (no‑op implementations)
    public Task LoadAsync(CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }

    public Task CommitAsync(CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }

    // Required sync methods
    public void Load()
    {
        // No-op
    }

    public void Commit()
    {
        // No-op
    }
}
