using Microsoft.AspNetCore.Http;
using System.Text.Json;

namespace CarRentalSystem.Helpers
{
    public static class SessionHelper
    {
        public static void SetObjectAsJson(this ISession session, string key, object value)
        {
            session.SetString(key, JsonSerializer.Serialize(value));
        }

        public static T? GetObjectFromJson<T>(this ISession session, string key)
        {
            var value = session.GetString(key);
            return value == null ? default : JsonSerializer.Deserialize<T>(value);
        }

        public static int GetUserId(this ISession session)
        {
            return session.GetInt32("UserId") ?? 0;
        }

        public static string GetUserName(this ISession session)
        {
            return session.GetString("UserName") ?? string.Empty;
        }

        public static string GetUserRole(this ISession session)
        {
            return session.GetString("UserRole") ?? string.Empty;
        }

        public static bool IsLoggedIn(this ISession session)
        {
            return session.GetInt32("UserId") != null;
        }

        public static bool IsAdmin(this ISession session)
        {
            return session.GetString("UserRole") == "Admin";
        }
    }
}
