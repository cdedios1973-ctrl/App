using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace ERP.Application.Security;

[InlineArray(51)] public struct CharBuffer51 { private byte _e0; }
[InlineArray(101)] public struct CharBuffer101 { private byte _e0; }
[InlineArray(151)] public struct CharBuffer151 { private byte _e0; }

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct UserLoginNative
{
    public long UserId;
    public CharBuffer51 UserName;
    public CharBuffer101 PasswordInput;
    public CharBuffer101 PasswordStored;
    public CharBuffer151 MachineAllowed;

    public static void SetString(Span<byte> buffer, string? value)
    {
        buffer.Clear();
        if (!string.IsNullOrEmpty(value))
            Encoding.UTF8.GetBytes(value.AsSpan(), buffer[..^1]);
    }
}

internal static partial class NativeSecurityBridge
{
    [LibraryImport("ErpCoreNative", EntryPoint = "validar_login_nativo")]
    internal static partial int ValidarLogin(ref UserLoginNative data);
}
