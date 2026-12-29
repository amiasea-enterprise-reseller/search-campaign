using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Moq;
using Amiasea.Reseller.AchievementExchange.Contract.Message.Data;
using Amiasea.Reseller.AchievementExchange.Data;
using Amiasea.Reseller.AchievementExchange.Data.Entity;
using Amiasea.Reseller.AchievementExchange.Data.MessageHandler;
using Wolverine;

namespace Amiasea.Reseller.SearchCampaign.Processing.Test.Tests;

public sealed class QualifiedListingAchievementRegistrationHandlerTests
{
    [Fact]
    public async Task Registration_Persists_Achievement_And_Emits_Logged_Message()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<AchievementExchangeDbContext>()
            .UseSqlite(connection)
            .Options;
        await using var db = new AchievementExchangeDbContext(options);
        await db.Database.EnsureCreatedAsync();

        AchievementLoggedInfoMessage? logged = null;
        var bus = new Mock<IMessageBus>();
        bus.Setup(b => b.PublishAsync(
                It.IsAny<AchievementLoggedInfoMessage>(),
                It.IsAny<DeliveryOptions>()))
            .Returns((AchievementLoggedInfoMessage message, DeliveryOptions _) =>
            {
                logged = message;
                return new ValueTask();
            });

        using var activity = new System.Diagnostics.Activity("test").Start();

        var handler = new QualifiedListingAchievementRegistrationHandler(db, bus.Object);
        var record = await handler.HandleAsync(
            new QualifiedListingAchievementRegistrationInfoMessage(
                1,
                2,
                "qualified",
                "SearchCampaign",
                DateTime.UtcNow,
                "corr-1",
                "[{\"partNumber\":\"A\"}]"),
            CancellationToken.None);

        var entity = await db.Achievements
            .OfType<QualifiedListingAchievement>()
            .SingleAsync();

        Assert.Equal(entity.Id, record.Id);
        Assert.Equal(activity.TraceId.ToString(), entity.TraceId);
        Assert.Equal(activity.SpanId.ToString(), entity.SpanId);
        Assert.Equal("[{\"partNumber\":\"A\"}]", entity.ItemizedProductsJson);

        Assert.NotNull(logged);
        Assert.Equal(entity.Id, logged.AchievementId);
        Assert.Equal("QualifiedListingAchievement", logged.AchievementType);
        Assert.Equal(entity.TraceId, logged.TraceId);
        Assert.Equal(entity.SpanId, logged.SpanId);
    }
}
