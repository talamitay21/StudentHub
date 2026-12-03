using StudentHub.Auth;

namespace StudentHub.Tests;

public class PasswordHashingTests
{
  [Fact]
  public void Verify_AcceptsTheOriginalPassword()
  {
    string hash = PasswordHashing.Hash("Correct-Horse-1");

    Assert.True(PasswordHashing.Verify("Correct-Horse-1", hash));
  }

  [Fact]
  public void Verify_RejectsAnotherPassword()
  {
    string hash = PasswordHashing.Hash("Correct-Horse-1");

    Assert.False(PasswordHashing.Verify("Wrong-Horse-2", hash));
  }

  [Fact]
  public void Hash_UsesADifferentSaltEachTime()
  {
    Assert.NotEqual(PasswordHashing.Hash("same-password"), PasswordHashing.Hash("same-password"));
  }

  [Theory]
  [InlineData("")]
  [InlineData("not-a-hash")]
  [InlineData("v2.100000.AAAA.BBBB")]
  public void Verify_RejectsMalformedHashes(string storedHash)
  {
    Assert.False(PasswordHashing.Verify("anything", storedHash));
  }
}
