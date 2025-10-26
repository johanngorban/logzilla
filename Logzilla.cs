using System.Runtime.InteropServices;

public static class Logzilla {
#if WINDOWS
    private const string LIB_NAME = "loggy.dll";
#elif LINUX
    private const string LIB_NAME = "loggy.so";
#else
    private const string LIB_NAME = "loggy.dylib";
#endif

    [DllImport(LIB_NAME, EntryPoint = "log_info")]
    public static extern int log_info(string msg);

    [DllImport(LIB_NAME, EntryPoint = "log_debug")]
    public static extern int log_debug(string msg);

    [DllImport(LIB_NAME, EntryPoint = "log_warning")]
    public static extern int log_warning(string msg);

    [DllImport(LIB_NAME, EntryPoint = "log_fatal")]
    public static extern int log_fatal(string msg);

    [DllImport(LIB_NAME, EntryPoint = "log_error")]
    public static extern int log_error(string msg);

    [DllImport(LIB_NAME, EntryPoint = "set_log_debug")]
    public static extern int set_log_debug();

    [DllImport(LIB_NAME, EntryPoint = "set_log_info")]
    public static extern int set_log_info();

    [DllImport(LIB_NAME, EntryPoint = "set_log_warning")]
    public static extern int set_log_warning();

    [DllImport(LIB_NAME, EntryPoint = "set_log_error")]
    public static extern int set_log_error();

    [DllImport(LIB_NAME, EntryPoint = "set_log_fatal_only")]
    public static extern int set_log_fatal_only();
}
