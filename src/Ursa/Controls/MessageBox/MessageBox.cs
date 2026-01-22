using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Styling;
using Ursa.Common;

namespace Ursa.Controls;

public static class MessageBox
{
    public static async Task<MessageBoxResult> ShowAsync(
        string message,
        string? title = null,
        MessageBoxIcon icon = MessageBoxIcon.None,
        MessageBoxButton button = MessageBoxButton.OK,
        string? styleClass = null)
    {
        var messageWindow = new MessageBoxWindow(button)
        {
            Content = message,
            Title = title,
            MessageIcon = icon
        };
        if (!string.IsNullOrWhiteSpace(styleClass))
        {
            var styles = styleClass!.Split(Constants.SpaceSeparator, StringSplitOptions.RemoveEmptyEntries);
            messageWindow.Classes.AddRange(styles);
        }
        var lifetime = Application.Current?.ApplicationLifetime;
        if (lifetime is not IClassicDesktopStyleApplicationLifetime classLifetime) return MessageBoxResult.None;
        var main = classLifetime.MainWindow;
        if (main is null)
        {
            messageWindow.Show();
            return MessageBoxResult.None;
        }

        var result = await messageWindow.ShowDialog<MessageBoxResult>(main);
        return result;
    }

    public static async Task<MessageBoxResult> ShowAsync(
        Window owner,
        string message,
        string title,
        MessageBoxIcon icon = MessageBoxIcon.None,
        MessageBoxButton button = MessageBoxButton.OK,
        string? styleClass = null)
    {
        var messageWindow = new MessageBoxWindow(button)
        {
            Content = message,
            Title = title,
            MessageIcon = icon
        };
        if (!string.IsNullOrWhiteSpace(styleClass))
        {
            var styles = styleClass!.Split(Constants.SpaceSeparator, StringSplitOptions.RemoveEmptyEntries);
            messageWindow.Classes.AddRange(styles!);
        }
        var result = await messageWindow.ShowDialog<MessageBoxResult>(owner);
        return result;
    }

    public static async Task<MessageBoxResult> ShowOverlayAsync(
        string message,
        string? title = null,
        string? hostId = null,
        MessageBoxIcon icon = MessageBoxIcon.None,
        MessageBoxButton button = MessageBoxButton.OK,
        int? toplevelHashCode = null,
        string? styleClass = null)
    {
        var host = OverlayDialogManager.GetHost(hostId, toplevelHashCode);
        if (host is null) return MessageBoxResult.None;
        var messageControl = new MessageBoxControl
        {
            Content = message,
            Title = title,
            Buttons = button,
            MessageIcon = icon,
            [KeyboardNavigation.TabNavigationProperty] = KeyboardNavigationMode.Cycle
        };
       
        if (!string.IsNullOrWhiteSpace(styleClass))
        {
            var styles = styleClass!.Split(Constants.SpaceSeparator, StringSplitOptions.RemoveEmptyEntries);
            messageControl.Classes.AddRange(styles!);
        }
        host.AddModalDialog(messageControl);
        var result = await messageControl.ShowAsync<MessageBoxResult>();
        return result;
    }

    public static async Task<MessageBoxResult> ShowLargeOverlayAsync(
        string message,
        string? title = null,
        MessageBoxIcon icon = MessageBoxIcon.None,
        MessageBoxButton button = MessageBoxButton.OK,
        string yesString = "",
        string noString = "",
        string cancelString = "",
        string okString = "")
    {
        var host = OverlayDialogManager.GetHost(null, null);
        if (host is null) return MessageBoxResult.None;
        var messageControl = new MessageBoxControl
        {
            Content = message,
            Title = title,
            Buttons = button,
            MessageIcon = icon,
            [KeyboardNavigation.TabNavigationProperty] = KeyboardNavigationMode.Cycle
        };
        if (Application.Current?.TryGetResource("LargeMessageBoxControl", ThemeVariant.Default, out var themeObj) == true
            && themeObj is ControlTheme theme)
        {
            messageControl.Theme = theme;
        }

        object? originalYes = null;
        object? originalNo = null;
        object? originalCancel = null;
        object? originalOk = null;
        var hadYes = false;
        var hadNo = false;
        var hadCancel = false;
        var hadOk = false;
        if (!string.IsNullOrEmpty(yesString))
        {
            hadYes = messageControl.Resources.TryGetValue("STRING_MENU_DIALOG_YES", out originalYes);
            messageControl.Resources["STRING_MENU_DIALOG_YES"] = yesString;
        }
        if (!string.IsNullOrEmpty(noString))
        {
            hadNo = messageControl.Resources.TryGetValue("STRING_MENU_DIALOG_NO", out originalNo);
            messageControl.Resources["STRING_MENU_DIALOG_NO"] = noString;
        }
        if (!string.IsNullOrEmpty(cancelString))
        {
            hadCancel = messageControl.Resources.TryGetValue("STRING_MENU_DIALOG_CANCEL", out originalCancel);
            messageControl.Resources["STRING_MENU_DIALOG_CANCEL"] = cancelString;
        }
        if (!string.IsNullOrEmpty(okString))
        {
            hadOk = messageControl.Resources.TryGetValue("STRING_MENU_DIALOG_OK", out originalOk);
            messageControl.Resources["STRING_MENU_DIALOG_OK"] = okString;
        }

        DialogControlBase.SetCanDragMove(messageControl, false);

        host.AddModalDialog(messageControl);
        try
        {
            var result = await messageControl.ShowAsync<MessageBoxResult>();
            return result;
        }
        finally
        {
            if (!string.IsNullOrEmpty(yesString))
            {
                if (hadYes) messageControl.Resources["STRING_MENU_DIALOG_YES"] = originalYes!;
                else messageControl.Resources.Remove("STRING_MENU_DIALOG_YES");
            }
            if (!string.IsNullOrEmpty(noString))
            {
                if (hadNo) messageControl.Resources["STRING_MENU_DIALOG_NO"] = originalNo!;
                else messageControl.Resources.Remove("STRING_MENU_DIALOG_NO");
            }
            if (!string.IsNullOrEmpty(cancelString))
            {
                if (hadCancel) messageControl.Resources["STRING_MENU_DIALOG_CANCEL"] = originalCancel!;
                else messageControl.Resources.Remove("STRING_MENU_DIALOG_CANCEL");
            }
            if (!string.IsNullOrEmpty(okString))
            {
                if (hadOk) messageControl.Resources["STRING_MENU_DIALOG_OK"] = originalOk!;
                else messageControl.Resources.Remove("STRING_MENU_DIALOG_OK");
            }
        }
    }
}
