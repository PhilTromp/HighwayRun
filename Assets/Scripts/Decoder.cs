
using System;
using System.Collections.Generic;
using System.Text;

public static class Decoder
{
    public static Message FromOSC(string payload)
    {
        string[] parts = payload.Split(',');

        string path = StringFromOSC(parts[0]);
        List<object> data = new List<object>();

        if (parts.Length > 1)
        {
            int positionInTypes = 0;
            byte[] dataTypes = Encoding.ASCII.GetBytes(parts[1]);

            int positionInPayload = parts[0].Length + LengthOfString(payload.Substring(parts[0].Length));
            while (dataTypes[positionInTypes] != 0)
            {
                switch ((char)dataTypes[positionInTypes])
                {
                    case 's':
                        {
                            int length = LengthOfString(payload.Substring(positionInPayload));
                            data.Add(StringFromOSC(payload.Substring(positionInPayload, length)));
                            positionInPayload += length;
                        }
                        break;
                    case 'i':
                        {
                            int length = 4;
                            data.Add(IntFromOSC(payload.Substring(positionInPayload, length)));
                            positionInPayload += length;
                        }
                        break;
                    case 'f':
                        {
                            int length = 4;
                            data.Add(FloatFromOSC(payload.Substring(positionInPayload, length)));
                            positionInPayload += length;
                        }
                        break;
                    case 'd':
                        {
                            int length = 8;
                            data.Add(DoubleFromOSC(payload.Substring(positionInPayload, length)));
                            positionInPayload += length;
                        }
                        break;
                }
                positionInTypes++;
            }
        }

        return new Message(path, data);
    }

    private static int LengthOfString(string substring)
    {
        int length = substring.IndexOf('\0') + 1;
        while (length % 4 != 0)
        {
            length++;
        }
        return length;
    }

    public static string StringFromOSC(string data)
    {
        return data.Replace('\0', ' ').Trim();
    }

    public static int IntFromOSC(string data)
    {
        byte[] bytes = Encoding.GetEncoding("ISO-8859-1").GetBytes(data);
        if (BitConverter.IsLittleEndian)
        {
            Array.Reverse(bytes);
        }
        return BitConverter.ToInt32(bytes, 0);
    }

    public static float FloatFromOSC(string data)
    {
        byte[] bytes = Encoding.GetEncoding("ISO-8859-1").GetBytes(data);
        if (BitConverter.IsLittleEndian)
        {
            Array.Reverse(bytes);
        }
        return BitConverter.ToSingle(bytes, 0);
    }

    public static double DoubleFromOSC(string data)
    {
        byte[] bytes = Encoding.GetEncoding("ISO-8859-1").GetBytes(data);
        if (BitConverter.IsLittleEndian)
        {
            Array.Reverse(bytes);
        }
        return BitConverter.ToDouble(bytes, 0);
    }
}
