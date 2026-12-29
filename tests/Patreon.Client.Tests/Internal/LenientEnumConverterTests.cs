using System.Text.Json;
using Patreon.Client.Models;

namespace Patreon.Client.Tests.Internal;

[TestClass]
public sealed class LenientEnumConverterTests
{
    [TestMethod]
    [DataRow("Paid", PatreonPaymentStatus.Paid)]
    [DataRow("Refunded by Patreon", PatreonPaymentStatus.RefundedByPatreon)]
    [DataRow("Partially Refunded", PatreonPaymentStatus.PartiallyRefunded)]
    [DataRow("Free Trial", PatreonPaymentStatus.FreeTrial)]
    [DataRow("Charged Back", PatreonPaymentStatus.Unknown)]
    [DataRow("2", PatreonPaymentStatus.Unknown)]
    public void Read_NameOrSomethingNew_NeverFails(string name, PatreonPaymentStatus expected) =>
        Assert.AreEqual(
            expected,
            JsonSerializer.Deserialize(
                $"\"{name}\"",
                PatreonJsonContext.Default.PatreonPaymentStatus
            )
        );
}
