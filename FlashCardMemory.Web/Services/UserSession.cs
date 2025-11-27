using System;
using FlashCardMemory.Web.Models;
using Microsoft.AspNetCore.Http;

namespace FlashCardMemory.Web.Services
{
    public interface IUserSession
    {
        AppMode AppMode { get; set; }
        int? CurrentUserId { get; set; }
        TrainingMode TrainingMode { get; set; }
    }

    /// <summary>
    /// Зберігає простий стан сесії користувача в HttpContext.Session:
    /// - поточний режим застосунку (User / Admin),
    /// - поточний користувач (для режиму User),
    /// - режим тренування (All / ErrorsOnly / HardOnly / NewOnly).
    /// </summary>
    public class UserSession : IUserSession
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        private const string AppModeKey = "AppMode";
        private const string CurrentUserIdKey = "CurrentUserId";
        private const string TrainingModeKey = "TrainingMode";

        public UserSession(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private ISession Session => _httpContextAccessor.HttpContext!.Session;

        public AppMode AppMode
        {
            get
            {
                var value = Session.GetString(AppModeKey);
                if (!string.IsNullOrEmpty(value) &&
                    Enum.TryParse<AppMode>(value, out var mode))
                {
                    return mode;
                }

                // Значення за замовчуванням – режим користувача
                return AppMode.User;
            }
            set
            {
                Session.SetString(AppModeKey, value.ToString());
            }
        }

        public int? CurrentUserId
        {
            get
            {
                return Session.GetInt32(CurrentUserIdKey);
            }
            set
            {
                if (value.HasValue)
                {
                    Session.SetInt32(CurrentUserIdKey, value.Value);
                }
                else
                {
                    Session.Remove(CurrentUserIdKey);
                }
            }
        }

        public TrainingMode TrainingMode
        {
            get
            {
                var value = Session.GetString(TrainingModeKey);
                if (!string.IsNullOrEmpty(value) &&
                    Enum.TryParse<TrainingMode>(value, out var mode))
                {
                    return mode;
                }

                return TrainingMode.All;
            }
            set
            {
                Session.SetString(TrainingModeKey, value.ToString());
            }
        }
    }
}
