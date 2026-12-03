using Microsoft.Win32;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Vario;

internal sealed record VoiceConfiguration(string Name, int Inflection);
internal enum SonicMode { Legacy = 0, Nvda = 1, Smooth = 2 }

internal interface IVoiceRegistry : IDisposable
{
    string ArchitectureName { get; }
    IReadOnlyList<VoiceConfiguration> ReadInstalledVoices();
    (IReadOnlyList<string> Voices, IReadOnlyList<string> Variants) DiscoverAvailableVoices();
    LegacySpeedSettings ReadLegacySpeedSettings();
    IVoiceRegistrySnapshot CaptureSnapshot();
    void Apply(IReadOnlyList<VoiceConfiguration> requestedVoices);
}

internal sealed class RegistryService : IVoiceRegistry
{
    private const string VoicesKey = @"SOFTWARE\Microsoft\Speech\Voices\Tokens";
    private const string PhoneConvertersKey = @"SOFTWARE\Microsoft\Speech\PhoneConverters\Tokens";
    private const string PhoneConverterKey = PhoneConvertersKey + @"\" + VoiceTokenPlan.TokenPrefix;
    private const string SettingsKey = @"SOFTWARE\eSpeak\Vario";
    private const string EngineClsid = "{A8E3B001-6A0D-43AA-8D41-080AAA307421}";
    private const string PhoneConverterClsid = "{9185F743-1143-4C28-86B5-BFF14F20E5C8}";
    private static readonly Regex TokenNamePattern = new("^" + VoiceTokenPlan.TokenPrefix + @"(?:_[0-9]+)?$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    private readonly RegistryKey machine;

    internal RegistryService()
    {
        RegistryView view = Environment.Is64BitProcess ? RegistryView.Registry64 : RegistryView.Registry32;
        machine = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view);
    }

    public string ArchitectureName => Environment.Is64BitProcess ? "64-bit" : "32-bit";

    public IReadOnlyList<VoiceConfiguration> ReadInstalledVoices()
    {
        using RegistryKey? tokens = machine.OpenSubKey(VoicesKey, writable: false);
        if (tokens is null)
            return Array.Empty<VoiceConfiguration>();

        return GetManagedTokenNames(tokens)
            .Select(name =>
            {
                using RegistryKey? token = tokens.OpenSubKey(name, writable: false);
                string? voiceName = token?.GetValue("VoiceName") as string;
                int inflection = token?.GetValue("Inflection") is int stored ? Math.Clamp(stored, 0, 100) : 50;
                return string.IsNullOrWhiteSpace(voiceName)
                    ? null
                    : new VoiceConfiguration(voiceName, inflection);
            })
            .Where(value => value is not null)
            .Select(value => value!)
            .DistinctBy(value => value.Name, StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    public (IReadOnlyList<string> Voices, IReadOnlyList<string> Variants) DiscoverAvailableVoices()
    {
        string root = Path.Combine(AppContext.BaseDirectory, "espeak-data", "voices");
        if (!Directory.Exists(root))
            throw new DirectoryNotFoundException(UiText.VoicesDirectoryMissing(root));

        List<string> voices = new();
        foreach (string file in Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories))
        {
            string relative = Path.GetRelativePath(root, file);
            string firstPart = relative.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)[0];
            if (firstPart.Equals("!v", StringComparison.OrdinalIgnoreCase) ||
                firstPart.Equals("test", StringComparison.OrdinalIgnoreCase))
                continue;
            voices.Add(Path.GetFileName(file));
        }

        string variantsRoot = Path.Combine(root, "!v");
        IEnumerable<string> variants = Directory.Exists(variantsRoot)
            ? Directory.EnumerateFiles(variantsRoot).Select(file => Path.GetFileName(file)!)
            : Array.Empty<string>();

        return (
            voices.Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(value => value, StringComparer.CurrentCultureIgnoreCase).ToArray(),
            variants.Where(value => !string.IsNullOrWhiteSpace(value)).Select(value => value!)
                .Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(value => value, StringComparer.CurrentCultureIgnoreCase).ToArray());
    }

    public LegacySpeedSettings ReadLegacySpeedSettings()
    {
        using RegistryKey? settings = machine.OpenSubKey(SettingsKey, writable: false);
        object? boost = settings?.GetValue("SonicBoost");
        object? mode = settings?.GetValue("SonicMode");
        SonicMode parsedMode = mode is int value && Enum.IsDefined((SonicMode)value)
            ? (SonicMode)value : SonicMode.Nvda;
        return new(boost is not null || mode is not null, boost is int enabled && enabled != 0, parsedMode);
    }

    public IVoiceRegistrySnapshot CaptureSnapshot() => RegistryStateSnapshot.Capture(machine,
        VoicesKey, PhoneConverterKey, TokenNamePattern);

    public void Apply(IReadOnlyList<VoiceConfiguration> requestedVoices)
    {
        VoiceConfiguration[] voices = requestedVoices
            .Where(value => !string.IsNullOrWhiteSpace(value.Name))
            .Select(value => new VoiceConfiguration(value.Name.Trim(), value.Inflection))
            .DistinctBy(value => value.Name, StringComparer.OrdinalIgnoreCase)
            .ToArray();
        if (voices.Length > 200)
            throw new InvalidOperationException(UiText.TooManyVoices(200));
        if (voices.Any(value => value.Inflection is < 0 or > 100))
            throw new InvalidOperationException(UiText.InvalidInflection);

        VoiceGenderCatalog genders = new(Path.Combine(AppContext.BaseDirectory, "espeak-data", "voices"));

        using RegistryKey tokens = machine.CreateSubKey(VoicesKey, writable: true)
            ?? throw new InvalidOperationException(UiText.VoiceRegistryUnavailable);
        string[] previousNames = GetManagedTokenNames(tokens).ToArray();
        RegisteredVoice[] existing = previousNames.Select(name =>
        {
            using RegistryKey? token = tokens.OpenSubKey(name, writable: false);
            return new RegisteredVoice(name, token?.GetValue("VoiceName") as string ?? string.Empty);
        }).ToArray();
        IReadOnlyList<PlannedVoice> plan = VoiceTokenPlan.Create(existing, voices);
        HashSet<string> desiredNames = new(StringComparer.OrdinalIgnoreCase);

        foreach (PlannedVoice voice in plan)
        {
            desiredNames.Add(voice.TokenName);
            WriteVoiceToken(tokens, voice.TokenName, voice.Configuration, genders.Resolve(voice.Configuration.Name));
            EnsurePhoneConverter(LanguageFromVoice(voice.Configuration.Name));
        }

        foreach (string obsolete in previousNames.Where(name => !desiredNames.Contains(name)))
            tokens.DeleteSubKeyTree(obsolete, throwOnMissingSubKey: false);

    }

    private static IEnumerable<string> GetManagedTokenNames(RegistryKey tokens) =>
        tokens.GetSubKeyNames()
            .Where(name => TokenNamePattern.IsMatch(name))
            .OrderBy(TokenIndex);

    private static int TokenIndex(string name)
    {
        int separator = name.IndexOf('_');
        return separator < 0 || !int.TryParse(name[(separator + 1)..], out int index) ? 0 : index;
    }

    private static void WriteVoiceToken(RegistryKey tokens, string keyName, VoiceConfiguration configuration, string gender)
    {
        string voice = configuration.Name;
        using RegistryKey token = tokens.CreateSubKey(keyName, writable: true)
            ?? throw new InvalidOperationException(UiText.CannotCreateVoiceToken(keyName));
        string displayVoice = voice.Equals("default", StringComparison.OrdinalIgnoreCase)
            ? "default" : voice.ToUpperInvariant();
        token.SetValue(string.Empty, "Mespeak r42 - " + displayVoice, RegistryValueKind.String);
        token.SetValue("CLSID", EngineClsid, RegistryValueKind.String);
        token.SetValue("Path", AppContext.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar), RegistryValueKind.String);
        token.SetValue("VoiceName", voice, RegistryValueKind.String);
        token.SetValue("Inflection", configuration.Inflection, RegistryValueKind.DWord);

        using RegistryKey attributes = token.CreateSubKey("Attributes", writable: true)
            ?? throw new InvalidOperationException(UiText.CannotCreateVoiceAttributes(keyName));
        attributes.SetValue("Name", "Mespeak r42 - " + displayVoice, RegistryValueKind.String);
        attributes.SetValue("Gender", gender, RegistryValueKind.String);
        attributes.SetValue("Age", "Adult", RegistryValueKind.String);
        attributes.SetValue("Language", LanguageFromVoice(voice), RegistryValueKind.String);
        attributes.SetValue("Vendor", "https://github.com/Pates2004", RegistryValueKind.String);
    }

    private void EnsurePhoneConverter(string languageCode)
    {
        using RegistryKey? converters = machine.OpenSubKey(PhoneConvertersKey);
        foreach (string name in converters?.GetSubKeyNames() ?? Array.Empty<string>())
        {
            using RegistryKey? installed = converters!.OpenSubKey(name);
            if (installed?.GetValue("PhoneMap") is not string map || map == "- 0001")
                continue;
            using RegistryKey? installedAttributes = installed.OpenSubKey("Attributes");
            if (installedAttributes?.GetValue("Language") is string supported &&
                supported.Split(';').Contains(languageCode, StringComparer.OrdinalIgnoreCase))
                return;
        }

        using RegistryKey converter = machine.CreateSubKey(PhoneConverterKey, writable: true)
            ?? throw new InvalidOperationException(UiText.PhoneConverterUnavailable);
        converter.SetValue("CLSID", PhoneConverterClsid, RegistryValueKind.String);
        converter.SetValue("PhoneMap", "- 0001", RegistryValueKind.String);
        using RegistryKey attributes = converter.CreateSubKey("Attributes", writable: true)
            ?? throw new InvalidOperationException(UiText.PhoneConverterAttributesUnavailable);
        string current = attributes.GetValue("Language") as string ?? string.Empty;
        HashSet<string> languages = current.Split(';', StringSplitOptions.RemoveEmptyEntries)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        if (languages.Add(languageCode))
            attributes.SetValue("Language", string.Join(';', languages), RegistryValueKind.String);
    }

    private static string LanguageFromVoice(string voice)
    {
        string baseVoice = voice.Split('+')[0].ToLowerInvariant();
        if (baseVoice == "pt-pt") return "816";
        if (baseVoice.StartsWith("mb-", StringComparison.Ordinal))
        {
            if (baseVoice.EndsWith("-en", StringComparison.Ordinal)) return "409";
            string mbCode = baseVoice.Length >= 5 ? baseVoice[..5] : baseVoice;
            if (MbrolaLanguages.TryGetValue(mbCode, out string? mbLanguage)) return mbLanguage;
        }

        string language = baseVoice.Split('-')[0];
        return LanguageCodes.TryGetValue(language, out string? code) ? code : "409";
    }

    private static readonly IReadOnlyDictionary<string, string> LanguageCodes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["af"]="436", ["az"]="42C", ["bg"]="402", ["bs"]="41A", ["ca"]="403", ["cs"]="405",
        ["cy"]="452", ["da"]="406", ["de"]="407", ["el"]="408", ["en"]="409", ["eo"]="409",
        ["es"]="40A", ["eu"]="42D", ["fi"]="40B", ["fr"]="40C", ["hi"]="439", ["hr"]="41A",
        ["hu"]="40E", ["hy"]="42B", ["id"]="421", ["is"]="40F", ["it"]="410", ["kn"]="44B",
        ["ko"]="412", ["ku"]="409", ["la"]="409", ["lv"]="426", ["mk"]="42F", ["mn"]="450",
        ["ne"]="461", ["nl"]="413", ["no"]="414", ["pl"]="415", ["pt"]="416", ["ro"]="418",
        ["ru"]="419", ["rw"]="487", ["sk"]="41B", ["sq"]="41C", ["sr"]="81A", ["sv"]="41D",
        ["sw"]="441", ["ta"]="449", ["tr"]="41F", ["vi"]="42A", ["zh"]="804"
    };

    private static readonly IReadOnlyDictionary<string, string> MbrolaLanguages = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["mb-af"]="436", ["mb-br"]="416", ["mb-ca"]="C0C", ["mb-cr"]="41A", ["mb-cz"]="405",
        ["mb-de"]="407", ["mb-en"]="809", ["mb-es"]="40A", ["mb-fr"]="40C", ["mb-gr"]="408",
        ["mb-hu"]="40E", ["mb-ic"]="40F", ["mb-in"]="439", ["mb-it"]="410", ["mb-mx"]="80A",
        ["mb-nl"]="413", ["mb-pl"]="415", ["mb-pt"]="816", ["mb-ro"]="418", ["mb-sw"]="41D",
        ["mb-us"]="409", ["mb-vz"]="200A"
    };

    public void Dispose() => machine.Dispose();
}
