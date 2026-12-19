using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace RPCommands.Services;

public static class WebhookService
{
    private static readonly HttpClient HttpClient = new();

    public static async Task SendWebhookAsync(string url, string message)
    {
        if (string.IsNullOrEmpty(url) || url.Contains("your_webhook_url"))
        {
            Logger.Warn("Webhook URL is not configured. Skipping webhook message.");
            return;
        }

        try
        {
            string jsonPayload = JsonSerializer.Serialize(new { content = message });

            using var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");
            using var response = await HttpClient.PostAsync(url, content).ConfigureAwait(false);

            if (!response.IsSuccessStatusCode)
            {
                string errorResponse = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                Logger.Error($"Failed to send webhook. Status: {response.StatusCode}, Response: {errorResponse}");
            }
        }
        catch (Exception ex)
        {
            Logger.Error($"An exception occurred while sending the webhook: {ex}");
        }
    }
}