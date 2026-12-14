using Microsoft.AspNetCore.Mvc;

namespace DeluxeAuto
{
    public enum NotificationType { Success, Info, Warning, Error }

    public static class NotificationExtensions
    {
        public static string KeyFor(NotificationType type) => "Notify." + type;

        public static void Notify(this Controller controller, NotificationType type, IEnumerable<string> messages)
        {
            var text = string.Join("\n", messages.Where(m => !string.IsNullOrWhiteSpace(m)));
            if (text.Length > 0)
            {
                controller.TempData[KeyFor(type)] = text;
            }
        }

        public static void NotifySuccess(this Controller controller, string message) =>
            controller.Notify(NotificationType.Success, new[] { message });

        public static void NotifyInfo(this Controller controller, string message) =>
            controller.Notify(NotificationType.Info, new[] { message });

        public static void NotifyWarning(this Controller controller, string message) =>
            controller.Notify(NotificationType.Warning, new[] { message });

        public static void NotifyError(this Controller controller, params string[] messages) =>
            controller.Notify(NotificationType.Error, messages);

        public static void NotifyError(this Controller controller, IEnumerable<string> messages) =>
            controller.Notify(NotificationType.Error, messages);
    }
}
