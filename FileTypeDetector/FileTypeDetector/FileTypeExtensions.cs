using System;

namespace FileTypeDetector;

public static class FileTypeExtensions
{
    public static bool IsPdf(byte[] data)
    {
        if (data == null || data.Length < 5) return false;
        return data[0] == 0x25 && data[1] == 0x50 && data[2] == 0x44 && data[3] == 0x46 && data[4] == 0x2D;
    }

    public static bool IsJpg(byte[] data)
    {
        if (data == null || data.Length < 3) return false;
        return data[0] == 0xFF && data[1] == 0xD8 && data[2] == 0xFF;
    }

    public static bool IsPng(byte[] data)
    {
        if (data == null || data.Length < 8) return false;
        return data[0] == 0x89 && data[1] == 0x50 && data[2] == 0x4E && data[3] == 0x47 &&
               data[4] == 0x0D && data[5] == 0x0A && data[6] == 0x1A && data[7] == 0x0A;
    }

    public static bool IsXls(byte[] data)
    {
        if (data == null || data.Length < 8) return false;
        return data[0] == 0xD0 && data[1] == 0xCF && data[2] == 0x11 && data[3] == 0xE0 &&
               data[4] == 0xA1 && data[5] == 0xB1 && data[6] == 0x1A && data[7] == 0xE1;
    }

    public static bool IsXlsx(byte[] data)
    {
        if (data == null || data.Length < 4) return false;
        return data[0] == 0x50 && data[1] == 0x4B && data[2] == 0x03 && data[3] == 0x04;
    }
}
