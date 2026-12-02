using System.Text.Json;
using Dhole.AuditLogs.Persistence.Messaging;
using Microsoft.Extensions.Configuration;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dhole.AuditLogs.UnitTests;

[TestClass]
public sealed class AnalyticsChangeTests
{
    [TestMethod]
    public void AuditHintIsCreateOnlyAndDoesNotIncludeAuditContents()
    {
        Assert.IsFalse(AnalyticsChange.IsEnabled(null));
        var id = Guid.NewGuid();
        var message = AnalyticsChange.Create(id,DateTimeOffset.UtcNow);
        using var doc = JsonDocument.Parse(message.PayloadJson);
        Assert.AreEqual(id,doc.RootElement.GetProperty("recordId").GetGuid());
        Assert.AreEqual("created",doc.RootElement.GetProperty("action").GetString());
        Assert.IsTrue(doc.RootElement.EnumerateObject().Select(x=>x.Name).ToHashSet().SetEquals(
            new[]{"eventId","sourceService","eventName","schemaVersion","occurredAtUtc","entityKind","recordId","action"}));
        Assert.ThrowsExactly<ArgumentException>(()=>AnalyticsChange.Create(Guid.Empty,DateTimeOffset.UtcNow));
        var config = new ConfigurationBuilder().Build();
        Assert.AreEqual(AnalyticsChange.StreamName,AnalyticsChange.ResolveStream(config));
        config["Redis:AnalyticsIngestion:StreamName"]="dhole.audit.events";
        Assert.ThrowsExactly<InvalidOperationException>(()=>AnalyticsChange.ResolveStream(config));
    }
}
