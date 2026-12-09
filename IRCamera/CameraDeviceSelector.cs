namespace IRCamera;

internal static class CameraDeviceSelector
{
    public static CameraDevice Select(IReadOnlyList<CameraDevice> devices)
    {
        var matching = devices.Where(device =>
            MatchesUsbId(device.Path, "2bdf") || MatchesUsbId(device.Path, "37b4")).ToArray();
        return matching.Length switch
        {
            0 => throw new InvalidOperationException("No supported GW192A camera was found (USB 2BDF:0102 or 37B4:0102)."),
            1 => matching[0],
            _ => throw new InvalidOperationException("More than one GW192A is connected. Leave one connected to avoid using another camera's calibration.")
        };
    }

    private static bool MatchesUsbId(string? path, string vendorId)
    {
        var id = $"usb#vid_{vendorId}&pid_0102";
        return path is not null &&
            (path.Contains(id + "&", StringComparison.OrdinalIgnoreCase) ||
             path.Contains(id + "#", StringComparison.OrdinalIgnoreCase));
    }
}
