using System.Text.Json;
using Microsoft.Extensions.Logging;
using ReleaseWatcher.Application.Abstractions;
using ReleaseWatcher.Application.Configuration;

namespace ReleaseWatcher.Infrastructure.Configuration;

/// <summary>
/// 以 JSON 读写 config.json。损坏时保留备份并回落到默认值，不静默丢配置。
/// </summary>
public sealed class JsonConfigStore(IAppPaths paths, ILogger<JsonConfigStore> logger) : IConfigStore
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true,
        // 与 docs/context/source/development-plan-ui.md 第三十九节的 camelCase 一致，并容忍手写大小写差异
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
    };

    public AppConfig Load()
    {
        if (!File.Exists(paths.ConfigFile))
        {
            return new AppConfig();
        }

        try
        {
            var json = File.ReadAllText(paths.ConfigFile);
            return JsonSerializer.Deserialize<AppConfig>(json, SerializerOptions) ?? new AppConfig();
        }
        catch (JsonException ex)
        {
            var backup = paths.ConfigFile + ".corrupt";
            File.Copy(paths.ConfigFile, backup, overwrite: true);
            logger.LogError(ex, "config.json 解析失败，已备份到 {Backup}，本次使用默认配置。", backup);
            return new AppConfig();
        }
    }

    public void Save(AppConfig config)
    {
        Directory.CreateDirectory(paths.DataDirectory);
        File.WriteAllText(paths.ConfigFile, JsonSerializer.Serialize(config, SerializerOptions));
    }
}
