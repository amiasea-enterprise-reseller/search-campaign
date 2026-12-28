using Microsoft.AspNetCore.Components;

namespace Amiasea.Reseller.SearchCampaign.Ui;

/// <summary>
/// Base class for pages backed by the GraphQL API. Data loading is deferred
/// until the interactive circuit is established so the page shell renders
/// instantly, and load failures (API unreachable, dependencies not ready)
/// fall back to a non-catastrophic polling loop instead of throwing.
/// </summary>
public abstract class SearchCampaignPageBase : ComponentBase, IDisposable
{
    private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(2);

    private CancellationTokenSource? _loadCts;

    protected bool IsLoading { get; set; } = true;
    protected string? LoadError { get; set; }

    protected override Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            _loadCts = new CancellationTokenSource();
            _ = LoadWithFallbackAsync(_loadCts.Token);
        }

        return Task.CompletedTask;
    }

    /// <summary>Loads page data. Throw on failure; the base class polls.</summary>
    protected abstract Task LoadAsync(CancellationToken cancellationToken);

    /// <summary>Runs a single load attempt after a mutation.</summary>
    protected async Task ReloadAsync()
    {
        IsLoading = true;
        LoadError = null;
        StateHasChanged();

        try
        {
            await LoadAsync(CancellationToken.None);
            IsLoading = false;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            LoadError = ex.Message;
            IsLoading = false;
        }

        StateHasChanged();
    }

    /// <summary>Restarts the deferred load + polling loop (e.g. after a filter change).</summary>
    protected void RestartLoad()
    {
        _loadCts?.Cancel();
        _loadCts = new CancellationTokenSource();
        _ = LoadWithFallbackAsync(_loadCts.Token);
    }

    private async Task LoadWithFallbackAsync(CancellationToken cancellationToken)
    {
        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    IsLoading = true;
                    LoadError = null;
                    StateHasChanged();

                    await LoadAsync(cancellationToken);

                    IsLoading = false;
                    StateHasChanged();
                    return;
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    // API unreachable or dependencies not ready yet: show a
                    // fallback message and poll again instead of failing.
                    LoadError = $"Cannot reach the API yet ({ex.Message}). Retrying automatically...";
                    IsLoading = false;
                    StateHasChanged();

                    await Task.Delay(PollInterval, cancellationToken);
                }
            }
        }
        catch (OperationCanceledException)
        {
            // Page disposed while polling.
        }
    }

    public void Dispose() => _loadCts?.Cancel();
}
