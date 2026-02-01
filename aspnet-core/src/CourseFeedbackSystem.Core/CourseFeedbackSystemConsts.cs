using CourseFeedbackSystem.Debugging;

namespace CourseFeedbackSystem;

public class CourseFeedbackSystemConsts
{
    public const string LocalizationSourceName = "CourseFeedbackSystem";

    public const string ConnectionStringName = "Default";

    public const bool MultiTenancyEnabled = true;


    /// <summary>
    /// Default pass phrase for SimpleStringCipher decrypt/encrypt operations
    /// </summary>
    public static readonly string DefaultPassPhrase =
        DebugHelper.IsDebug ? "gsKxGZ012HLL3MI5" : "e25f33d41f0843a9a07f165856f79b3b";
}

