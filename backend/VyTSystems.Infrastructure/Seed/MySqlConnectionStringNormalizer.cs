using MySql.Data.MySqlClient;

namespace VyTSystems.Infrastructure.Seed;

/// <summary>
/// Normaliza cadenas de conexión MySQL / TiDB Cloud aceptando formato ADO.NET o URI mysql://.
/// </summary>
public static class MySqlConnectionStringNormalizer
{
    public static string Normalize(string rawConnectionString)
    {
        var trimmed = rawConnectionString.Trim();

        if (trimmed.StartsWith("mysql://", StringComparison.OrdinalIgnoreCase) ||
            trimmed.StartsWith("mysqls://", StringComparison.OrdinalIgnoreCase))
        {
            return ConvertUriToConnectionString(trimmed);
        }

        var builder = new MySqlConnectionStringBuilder(trimmed);
        var isTiDbCloud = builder.Server?.Contains("tidbcloud.com", StringComparison.OrdinalIgnoreCase) == true;

        if (isTiDbCloud)
        {
            if (builder.Port == 0 || builder.Port == 3306)
            {
                // TiDB Cloud escucha en 4000 salvo que el usuario haya especificado otro puerto explícito en la cadena.
                if (!trimmed.Contains("Port=", StringComparison.OrdinalIgnoreCase))
                {
                    builder.Port = 4000;
                }
            }

            if (!trimmed.Contains("SslMode=", StringComparison.OrdinalIgnoreCase) &&
                !trimmed.Contains("SSL Mode=", StringComparison.OrdinalIgnoreCase))
            {
                builder.SslMode = MySqlSslMode.Required;
            }
            else if ((builder.SslMode == MySqlSslMode.VerifyCA || builder.SslMode == MySqlSslMode.VerifyFull) &&
                     string.IsNullOrWhiteSpace(builder.SslCa))
            {
                var defaultLinuxCa = "/etc/ssl/certs/ca-certificates.crt";
                if (File.Exists(defaultLinuxCa))
                {
                    builder.SslCa = defaultLinuxCa;
                }
                else
                {
                    builder.SslMode = MySqlSslMode.Required;
                }
            }
        }

        return builder.ConnectionString;
    }

    private static string ConvertUriToConnectionString(string uriText)
    {
        var uri = new Uri(uriText);
        var userInfo = uri.UserInfo.Split(':', 2);
        var user = userInfo.Length > 0 ? Uri.UnescapeDataString(userInfo[0]) : string.Empty;
        var password = userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : string.Empty;
        var database = uri.AbsolutePath.Trim('/');

        var builder = new MySqlConnectionStringBuilder
        {
            Server = uri.Host,
            Port = uri.Port > 0 ? (uint)uri.Port : 4000u,
            Database = string.IsNullOrWhiteSpace(database) ? "test" : database,
            UserID = user,
            Password = password,
            SslMode = uri.Host.Contains("tidbcloud.com", StringComparison.OrdinalIgnoreCase) ||
                      uri.Scheme.Equals("mysqls", StringComparison.OrdinalIgnoreCase) ||
                      uri.Query.Contains("ssl", StringComparison.OrdinalIgnoreCase)
                ? MySqlSslMode.Required
                : MySqlSslMode.Preferred
        };

        return builder.ConnectionString;
    }
}
