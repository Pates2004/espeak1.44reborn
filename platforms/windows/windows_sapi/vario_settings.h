#pragma once

#include <windows.h>
#include <wchar.h>

namespace VarioSettings {

struct SpeedSettings {
    bool boost;
    DWORD mode;
    int multiplier;
    int wordGapMs = 0;
    int phrasePauseMs = 0;
    int sentencePauseMs = 0;
};

struct LegacySpeedSettings {
    bool present;
    bool boost;
    DWORD mode;
};

inline bool LegacyExists(const wchar_t* name)
{
    HKEY key = nullptr;
    if (RegOpenKeyExW(HKEY_LOCAL_MACHINE, L"SOFTWARE\\eSpeak\\Vario", 0,
                     KEY_QUERY_VALUE, &key) != ERROR_SUCCESS) return false;
    const LONG result = RegQueryValueExW(key, name, nullptr, nullptr, nullptr, nullptr);
    RegCloseKey(key);
    return result == ERROR_SUCCESS;
}

inline DWORD ReadLegacy(const wchar_t* name, DWORD fallback)
{
    HKEY key = nullptr;
    if (RegOpenKeyExW(HKEY_LOCAL_MACHINE, L"SOFTWARE\\eSpeak\\Vario", 0,
                     KEY_QUERY_VALUE, &key) != ERROR_SUCCESS) return fallback;
    DWORD value = fallback;
    DWORD type = 0;
    DWORD size = sizeof(value);
    const LONG result = RegQueryValueExW(key, name, nullptr, &type,
        reinterpret_cast<BYTE*>(&value), &size);
    RegCloseKey(key);
    return result == ERROR_SUCCESS && type == REG_DWORD && size == sizeof(value)
        ? value : fallback;
}

inline SpeedSettings ResolveSpeedSettings(const wchar_t* boost, const wchar_t* mode,
                                         const LegacySpeedSettings& legacy, const wchar_t* multiplier = L"")
{
    const bool migrate = (boost[0] == L'\0' || mode[0] == L'\0') && legacy.present;
    SpeedSettings result = {migrate && legacy.boost,
        migrate ? (legacy.mode <= 2 ? legacy.mode : 1) : 2, 3};
    if (wcscmp(boost, L"0") == 0) result.boost = false;
    else if (wcscmp(boost, L"1") == 0) result.boost = true;
    if (wcscmp(mode, L"0") == 0) result.mode = 0;
    else if (wcscmp(mode, L"1") == 0) result.mode = 1;
    else if (wcscmp(mode, L"2") == 0) result.mode = 2;
    if (wcscmp(multiplier, L"10") == 0) result.multiplier = 10;
    else if (multiplier[0] >= L'1' && multiplier[0] <= L'9' && multiplier[1] == L'\0')
        result.multiplier = multiplier[0] - L'0';
    return result;
}

inline bool ReadSettingsPath(wchar_t (&path)[32768])
{
    static const wchar_t module_marker = 0;
    HMODULE module = nullptr;
    if (!GetModuleHandleExW(GET_MODULE_HANDLE_EX_FLAG_FROM_ADDRESS |
                           GET_MODULE_HANDLE_EX_FLAG_UNCHANGED_REFCOUNT,
                           &module_marker, &module)) return false;
    const DWORD length = GetModuleFileNameW(module, path, _countof(path));
    if (length == 0 || length >= _countof(path)) return false;
    wchar_t* separator = wcsrchr(path, L'\\');
    if (separator == nullptr) return false;
    const size_t remaining = _countof(path) - static_cast<size_t>(separator + 1 - path);
    return wcscpy_s(separator + 1, remaining, L"vario.ini") == 0;
}

inline int ReadPause(const wchar_t* path, const wchar_t* name, int maximum)
{
    const UINT value = GetPrivateProfileIntW(L"Settings", name, 0, path);
    if (value > static_cast<UINT>(maximum)) return 0;
    return static_cast<int>((value + 5) / 10 * 10);
}

inline SpeedSettings ReadSpeedSettings()
{
    wchar_t boost[32] = {};
    wchar_t mode[32] = {};
    wchar_t multiplier[32] = {};
    wchar_t path[32768];
    const bool havePath = ReadSettingsPath(path);
    if (havePath) {
        GetPrivateProfileStringW(L"Settings", L"SonicBoost", L"", boost, _countof(boost), path);
        GetPrivateProfileStringW(L"Settings", L"SonicMode", L"", mode, _countof(mode), path);
        GetPrivateProfileStringW(L"Settings", L"SonicMultiplier", L"", multiplier, _countof(multiplier), path);
    }
    LegacySpeedSettings legacy = {};
    if (boost[0] == L'\0' || mode[0] == L'\0') {
        legacy.present = LegacyExists(L"SonicBoost") || LegacyExists(L"SonicMode");
        legacy.boost = ReadLegacy(L"SonicBoost", 0) != 0;
        legacy.mode = ReadLegacy(L"SonicMode", 1);
    }
    SpeedSettings settings = ResolveSpeedSettings(boost, mode, legacy, multiplier);
    if (havePath) {
        settings.wordGapMs = ReadPause(path, L"WordGapMs", 300);
        settings.phrasePauseMs = ReadPause(path, L"PhrasePauseMs", 500);
        settings.sentencePauseMs = ReadPause(path, L"SentencePauseMs", 1000);
    }
    return settings;
}

} // namespace VarioSettings
