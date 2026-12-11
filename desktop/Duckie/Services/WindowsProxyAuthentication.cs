using System.ComponentModel;
using System.Runtime.InteropServices;

namespace Duckie.Services;

// SSPI uses the current process identity. No password or authentication tokens are persisted.
internal sealed class WindowsProxyAuthentication : IDisposable
{
    [StructLayout(LayoutKind.Sequential)]
    private struct Handle { public IntPtr Lower, Upper; }
    [StructLayout(LayoutKind.Sequential)]
    private struct Buffer { public int Size, Type; public IntPtr Data; }
    [StructLayout(LayoutKind.Sequential)]
    private struct Descriptor { public int Version, Count; public IntPtr Buffers; }

    [DllImport("secur32.dll", CharSet = CharSet.Unicode)]
    private static extern int AcquireCredentialsHandle(string principal, string package, int usage,
        IntPtr logon, IntPtr auth, IntPtr key, IntPtr argument, out Handle credential, out long expiry);
    [DllImport("secur32.dll", CharSet = CharSet.Unicode)]
    private static extern int InitializeSecurityContext(ref Handle credential, IntPtr context, string target,
        int flags, int reserved, int representation, IntPtr input, int reserved2,
        out Handle newContext, ref Descriptor output, out int attributes, out long expiry);
    [DllImport("secur32.dll")]
    private static extern int DeleteSecurityContext(ref Handle context);
    [DllImport("secur32.dll")]
    private static extern int FreeCredentialsHandle(ref Handle credential);

    private Handle credential, context;
    private bool hasContext, disposed;

    public WindowsProxyAuthentication()
    {
        int status = AcquireCredentialsHandle(null, "NTLM", 2, IntPtr.Zero, IntPtr.Zero,
            IntPtr.Zero, IntPtr.Zero, out credential, out _);
        if (status != 0) throw new Win32Exception(status);
    }

    public string NextToken(string challenge, string host)
    {
        IntPtr outputData = Marshal.AllocHGlobal(65536);
        IntPtr outputBuffer = Marshal.AllocHGlobal(Marshal.SizeOf<Buffer>());
        IntPtr inputData = IntPtr.Zero, inputBuffer = IntPtr.Zero, inputDescriptor = IntPtr.Zero;
        IntPtr previousContext = IntPtr.Zero;
        try
        {
            Marshal.StructureToPtr(new Buffer { Size = 65536, Type = 2, Data = outputData }, outputBuffer, false);
            var output = new Descriptor { Count = 1, Buffers = outputBuffer };
            if (challenge != null)
            {
                byte[] bytes = Convert.FromBase64String(challenge);
                inputData = Marshal.AllocHGlobal(bytes.Length);
                Marshal.Copy(bytes, 0, inputData, bytes.Length);
                inputBuffer = Marshal.AllocHGlobal(Marshal.SizeOf<Buffer>());
                Marshal.StructureToPtr(new Buffer { Size = bytes.Length, Type = 2, Data = inputData }, inputBuffer, false);
                inputDescriptor = Marshal.AllocHGlobal(Marshal.SizeOf<Descriptor>());
                Marshal.StructureToPtr(new Descriptor { Count = 1, Buffers = inputBuffer }, inputDescriptor, false);
            }
            if (hasContext)
            {
                previousContext = Marshal.AllocHGlobal(Marshal.SizeOf<Handle>());
                Marshal.StructureToPtr(context, previousContext, false);
            }
            int status = InitializeSecurityContext(ref credential, previousContext, "HTTP/" + host,
                0, 0, 0x10, inputDescriptor, 0, out var nextContext, ref output, out _, out _);
            if (status != 0 && status != 0x90312) throw new Win32Exception(status);
            context = nextContext;
            hasContext = true;
            var result = Marshal.PtrToStructure<Buffer>(outputBuffer);
            byte[] token = new byte[result.Size];
            Marshal.Copy(result.Data, token, 0, token.Length);
            return Convert.ToBase64String(token);
        }
        finally
        {
            foreach (var pointer in new[] { outputData, outputBuffer, inputData, inputBuffer, inputDescriptor, previousContext })
                if (pointer != IntPtr.Zero) Marshal.FreeHGlobal(pointer);
        }
    }

    public void Dispose()
    {
        if (disposed) return;
        disposed = true;
        if (hasContext) DeleteSecurityContext(ref context);
        FreeCredentialsHandle(ref credential);
    }
}
