using System;
using UnityEngine;

namespace ProjectEclipse.ClientFramework.Device
{
    public sealed class DeviceInfo
    {
        public string Platform { get; set; } = "";
        public string OperatingSystem { get; set; } = "";
        public int ScreenWidth { get; set; }
        public int ScreenHeight { get; set; }
        public int RefreshRate { get; set; }
        public float ScreenDpi { get; set; }
        public string Language { get; set; } = "";
        public long MemorySizeMb { get; set; }
        public string GraphicsDeviceName { get; set; } = "";
        public string CpuType { get; set; } = "";
        public float BatteryLevel { get; set; } = -1f;
    }

    public interface IDeviceInfoService
    {
        DeviceInfo GetDeviceInfo();
    }

    public class DeviceInfoService : IDeviceInfoService
    {
        public DeviceInfo GetDeviceInfo()
        {
            var di = new DeviceInfo
            {
                Platform = Application.platform.ToString(),
                OperatingSystem = SystemInfo.operatingSystem,
                ScreenWidth = Screen.width,
                ScreenHeight = Screen.height,
                RefreshRate = Screen.currentResolution.refreshRate,
                ScreenDpi = Screen.dpi,
                Language = Application.systemLanguage.ToString(),
                MemorySizeMb = SystemInfo.systemMemorySize,
                GraphicsDeviceName = SystemInfo.graphicsDeviceName,
                CpuType = SystemInfo.processorType,
            };

            try
            {
                #if UNITY_ANDROID || UNITY_IOS
                di.BatteryLevel = SystemInfo.batteryLevel;
                #else
                di.BatteryLevel = SystemInfo.batteryLevel;
                #endif
            }
            catch
            {
                di.BatteryLevel = -1f;
            }

            return di;
        }
    }
}
