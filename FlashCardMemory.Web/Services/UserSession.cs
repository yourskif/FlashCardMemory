using System;
using System.Globalization;
using FlashCardMemory.Web.Models;
using Microsoft.AspNetCore.Http;

namespace FlashCardMemory.Web.Services
{
    public class UserSession : IUserSession
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        private ISession Session => _httpContextAccessor.HttpContext!.Session;

        private const string SelectedUserIdKey = "SelectedUserId";
        private const string AppModeKey = "AppMode";
        private const string TrainingModeKey = "TrainingMode";
        private const string IntervalFactorKey = "IntervalFactor";
        private const string IsGlobalAdminKey = "IsGlobalAdmin";

        public UserSession(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public int? SelectedUserId
        {
            get => Session.GetInt32(SelectedUserIdKey);
            set
            {
                if (value.HasValue)
                    Session.SetInt32(SelectedUserIdKey, value.Value);
                else
                    Session.Remove(SelectedUserIdKey);
            }
        }

        public int? CurrentUserId
        {
            get => SelectedUserId;
            set => SelectedUserId = value;
        }

        public AppMode AppMode
        {
            get
            {
                var value = Session.GetString(AppModeKey);
                return Enum.TryParse<AppMode>(value, out var mode) ? mode : AppMode.User;
            }
            set => Session.SetString(AppModeKey, value.ToString());
        }

        public TrainingMode TrainingMode
        {
            get
            {
                var value = Session.GetString(TrainingModeKey);
                return Enum.TryParse<TrainingMode>(value, out var mode) ? mode : TrainingMode.All;
            }
            set => Session.SetString(TrainingModeKey, value.ToString());
        }

        public double IntervalFactor
        {
            get
            {
                var value = Session.GetString(IntervalFactorKey);
                return double.TryParse(
                    value,
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out var d)
                    ? d
                    : 1.0;
            }
            set => Session.SetString(IntervalFactorKey, value.ToString(CultureInfo.InvariantCulture));
        }

        public bool IsGlobalAdmin
        {
            get
            {
                var value = Session.GetString(IsGlobalAdminKey);
                return bool.TryParse(value, out var b) && b;
            }
            set => Session.SetString(IsGlobalAdminKey, value.ToString());
        }
    }
}
