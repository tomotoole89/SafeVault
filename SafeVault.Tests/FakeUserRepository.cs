using SafeVault.Models;
using SafeVault.Services;

public class FakeUserRepository : UserRepository
{
    public bool AddUserCalled { get; private set; }

    public FakeUserRepository() : base("FakeConnection") { }

    public override void AddUser(UserInput input)
    {
        AddUserCalled = true;
        // Do nothing — this is a fake
    }
}
