namespace Patreon.Client.Tests;

/// <summary>What a request asks for when it does not say.</summary>
[TestClass]
public sealed class PatreonFieldsTests
{
    [TestMethod]
    [DataRow("access-rule", "access_rule_type")]
    [DataRow("deliverable", "delivery_status,due_at,completed_at")]
    [DataRow("live", "title,description,state,scheduled_for,rtmp_url,stream_key")]
    [DataRow("gadget", "")]
    public void Of_Type_NamesItsAttributes(string type, string expected)
    {
        Assert.AreEqual(expected, string.Join(',', PatreonFields.Of(type)));
    }

    [TestMethod]
    public void MemberAndUser_LeaveOutTheEmailAddress()
    {
        Assert.Contains("full_name", PatreonFields.Member);
        Assert.DoesNotContain("email", PatreonFields.Member);
        Assert.Contains("is_email_verified", PatreonFields.User);
        Assert.DoesNotContain("email", PatreonFields.User);
    }
}
