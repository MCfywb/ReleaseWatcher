using ReleaseWatcher.Application.Configuration;

namespace ReleaseWatcher.Application.Abstractions;

/// <summary>
/// 读写 config.json。GitHub Token 等密钥不得进入此存储。
/// </summary>
public interface IConfigStore
{
    /// <summary>读取配置；文件不存在或损坏时返回默认值。</summary>
    AppConfig Load();

    /// <summary>写入配置。</summary>
    void Save(AppConfig config);
}
