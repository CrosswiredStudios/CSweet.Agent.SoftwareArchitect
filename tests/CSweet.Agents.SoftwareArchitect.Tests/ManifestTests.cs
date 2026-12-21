using System.Text.Json;
using CSweet.Agent.SDK;
using CSweet.WorkManagement.Contracts;

namespace CSweet.Agents.SoftwareArchitect.Tests;

public sealed class ManifestTests
{
    [Fact]
    public async Task ManifestLoadsAndMatchesImplementation()
    {
        var root = RepositoryRoot();
        var path = Path.Combine(root, "csweet-plugin.json");
        var manifest = await AgentManifestLoader.LoadAsync(path, CancellationToken.None);
        var agent = new SoftwareArchitectAgent();

        Assert.Equal(agent.AgentId, manifest.Id);
        Assert.Equal(agent.Version, manifest.Version);
        Assert.Contains(SoftwareArchitectProfile.DesignCapability, manifest.Capabilities);
        Assert.Contains(SoftwareArchitectProfile.PublishCapability, manifest.Capabilities);
        Assert.Contains(SoftwareArchitectProfile.DesignCapabilityV2, manifest.Capabilities);
        Assert.Contains(SoftwareArchitectProfile.PublishCapabilityV2, manifest.Capabilities);
        Assert.Contains(SoftwareArchitectProfile.PublishStoryTasksCapability, manifest.Capabilities);
        Assert.Contains(AgentConfigurationCapabilities.Describe, manifest.Capabilities);
        Assert.Contains(AgentConfigurationCapabilities.Update, manifest.Capabilities);
        Assert.Equal("OnDemand", manifest.Runtime.DefaultActivationMode);
        Assert.Equal(1, manifest.Runtime.MaximumConcurrentJobs);
        using var document = JsonDocument.Parse(await File.ReadAllTextAsync(path));
        Assert.Equal("individual-contributor.v1",
            document.RootElement.GetProperty("rolePolicy").GetProperty("profile").GetString());
        Assert.Equal("software-architect",
            document.RootElement.GetProperty("rolePolicy").GetProperty("declaredRoleKeys")[0].GetString());
        var configuration = document.RootElement.GetProperty("configuration").EnumerateArray().ToArray();
        Assert.Equal(
            SoftwareArchitectProfile.DefaultContextWindowTokens,
            configuration.Single(field => field.GetProperty("key").GetString() == "maxContextWindowTokens")
                .GetProperty("defaultValue").GetInt32());
        var outputTokens = configuration.Single(field =>
            field.GetProperty("key").GetString() == "maxOutputTokens");
        Assert.False(configuration.Single(field => field.GetProperty("key").GetString() ==
            "maxContextWindowTokens").TryGetProperty("maximum", out _));
        Assert.False(outputTokens.TryGetProperty("maximum", out _));
        Assert.Equal(
            SoftwareArchitectProfile.DefaultOutputTokens,
            outputTokens.GetProperty("defaultValue").GetInt32());
        Assert.Equal("maxContextWindowTokens", outputTokens.GetProperty("lessThanFieldKey").GetString());
        Assert.Equal(
            SoftwareArchitectProfile.DefaultSprintLengthDays,
            configuration.Single(field => field.GetProperty("key").GetString() == "defaultSprintLengthDays")
                .GetProperty("defaultValue").GetInt32());
        Assert.True(File.Exists(Path.Combine(
            root,
            manifest.Runtime.ProjectPath!.Replace('/', Path.DirectorySeparatorChar))));
    }

    [Fact]
    public void ManifestRequestsOnlyReviewedArchitectureAuthority()
    {
        using var document = JsonDocument.Parse(
            File.ReadAllText(Path.Combine(RepositoryRoot(), "csweet-plugin.json")));
        var root = document.RootElement;
        var required = root.GetProperty("requires")
            .EnumerateArray()
            .Select(x => x.GetProperty("name").GetString()!)
            .ToArray();

        Assert.Equal(
            [ProjectPipelineCapabilities.Read, WorkDeliveryCapabilities.Read, WorkDeliveryCapabilities.Evidence, WorkDeliveryCapabilities.Configure,
                "work.calendar.read.v1", "work.calendar.create.v1", "work.calendar.update.v1", "work.calendar.cancel.v1", "work.calendar.schedule.v1",
                PlatformCapabilities.AgentOperatingStateRead,
                PlatformCapabilities.AgentOperatingStateWrite,
                MemoryCapabilities.BusinessRead,
                MemoryCapabilities.BusinessPropose,
                MemoryCapabilities.UserRead,
                MemoryCapabilities.UserPropose,
                PersonalTodoCapabilities.Read,
                PersonalTodoCapabilities.Add,
                PersonalTodoCapabilities.Reorder,
                PersonalTodoCapabilities.Requeue,
                PersonalTodoCapabilities.Claim,
                PersonalTodoCapabilities.Complete,
                PersonalTodoCapabilities.Block,
                PersonalTodoCapabilities.Release,
                PlatformCapabilities.LlmChatStream,
                PlatformCapabilities.BusinessProfileRead,
                PlatformCapabilities.OrganizationSnapshotRead,
                PlatformCapabilities.TeamRosterRead,
                CommunicationCapabilities.ChatRead,
                CommunicationCapabilities.ChatCreate,
                CommunicationCapabilities.MessageSend,
                CommunicationCapabilities.CoordinationRespond,
                CommunicationCapabilities.CoordinationStartWork,
                CommunicationCapabilities.CoordinationStartBoard,
                CommunicationCapabilities.CoordinationList,
                CommunicationCapabilities.CoordinationRead,
                CommunicationCapabilities.CoordinationCancel,
                AgentLifecycleCapabilities.CompleteOnboarding,
                WorkBoardCapabilities.Read,
                WorkItemCapabilities.Read,
                WorkItemCapabilities.ReadTypes,
                WorkItemCapabilities.RevisePlanning,
                WorkItemCapabilities.DecideApproval,
                WorkItemCapabilities.ReadComments,
                WorkItemCapabilities.Comment,
                WorkItemCapabilities.CommentUpdate,
                WorkItemCapabilities.CommentDelete,
                WorkItemCapabilities.Create,
                WorkItemCapabilities.FinalizeDelivery,
                WorkItemCapabilities.Estimate,
                WorkItemCapabilities.Move,
                WorkSprintCapabilities.Read,
                WorkSprintCapabilities.Create,
                WorkSprintCapabilities.ManageScope,
                WorkSprintCapabilities.ReadReports,
                WorkOrchestrationCapabilities.Read,
                WorkOrchestrationCapabilities.Retry,
                GitWorkspaceCapabilities.History,
                GitMergeCapabilities.Review,
                GitMergeCapabilities.Authorize,
                SourceControlCapabilities.ProvisionRepository,
                WorkstreamCapabilityNames.ReadV1, ..DelegationCapabilities.All
            ],
            required);
        Assert.Empty(root.GetProperty("credentials").EnumerateArray());
        Assert.Equal("None", root.GetProperty("webAccess").GetProperty("mode").GetString());
        Assert.Empty(root.GetProperty("webAccess").GetProperty("rules").EnumerateArray());
        Assert.Equal("None", root.GetProperty("runtime").GetProperty("workspaceAccess").GetString());
        Assert.Equal(
            ["com.csweet.calendar.reminder-due.v1", PersonalTodoEvents.Available, CommunicationEvents.MessageMentioned,
                AgentLifecycleEvents.Onboarded, CommunicationEvents.MessageReceived,
                AgentCoordinationEvents.TurnRequested, WorkItemEvents.ApprovalRequired,
                AgentAttentionEvents.ReviewDue, DelegationCapabilities.Received, DelegationCapabilities.Changed],
            root.GetProperty("events").GetProperty("subscribes")
                .EnumerateArray().Select(x => x.GetString()!).ToArray());
        Assert.DoesNotContain(GitWorkspaceCapabilities.Prepare, required);
        Assert.DoesNotContain(WorkItemCapabilities.Start, required);
        Assert.DoesNotContain(WorkItemCapabilities.Complete, required);
        Assert.DoesNotContain(WorkSprintCapabilities.Start, required);
        Assert.DoesNotContain(WorkSprintCapabilities.Complete, required);
    }

    [Fact]
    public void SourceContainsNoShellFileOrAmbientInfrastructureAccess()
    {
        var source = string.Join(
            "\n",
            Directory.EnumerateFiles(
                    Path.Combine(RepositoryRoot(), "src"),
                    "*.cs",
                    SearchOption.AllDirectories)
                .Select(File.ReadAllText));
        Assert.DoesNotContain("LocalShellExecutor", source, StringComparison.Ordinal);
        Assert.DoesNotContain("FileSystemAgentFileStore", source, StringComparison.Ordinal);
        Assert.DoesNotContain("new HttpClient", source, StringComparison.Ordinal);
        Assert.DoesNotContain("System.Diagnostics.Process", source, StringComparison.Ordinal);
        Assert.DoesNotContain("JsonRpc", source, StringComparison.Ordinal);
    }

    private static string RepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null &&
               !File.Exists(Path.Combine(directory.FullName, "CSweet.Agents.SoftwareArchitect.slnx")))
            directory = directory.Parent;
        return directory?.FullName
            ?? throw new InvalidOperationException("Repository root was not found.");
    }
}
