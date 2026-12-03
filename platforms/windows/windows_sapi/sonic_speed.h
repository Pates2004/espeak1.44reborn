#pragma once

#include <cmath>

// SAPI rates are -10..+10; the native engine accepts 80..450 WPM.
namespace SonicSpeed {
enum class Mode : int { Legacy = 0, Nvda = 1, Smooth = 2 };
constexpr int SmoothThreshold = 300;
constexpr int DefaultMultiplier = 3;

inline int SmoothRate(int master, int fragment_adjustment = 0, int multiplier = DefaultMultiplier)
{
    static const int rates[21] = {80, 95, 110, 124, 142, 159, 180, 208, 240, 270, 300,
                                  349, 405, 471, 547, 636, 739, 859, 998, 1161, 1350};
    const long long index = static_cast<long long>(master) + fragment_adjustment + 10;
    const int position = index < 0 ? 0 : index > 20 ? 20 : static_cast<int>(index);
    if (position <= 10 || multiplier == DefaultMultiplier) return rates[position];
    const double ratio = static_cast<double>(450 * multiplier) / SmoothThreshold;
    return static_cast<int>(SmoothThreshold * std::pow(ratio, (position - 10) / 10.0) + 0.5);
}

inline int Rate(int master, int fragment_adjustment = 0)
{
    static const int rates[21] = {80, 110, 124, 133, 142, 151, 159, 168, 174, 180, 187,
                                  196, 208, 220, 240, 270, 300, 335, 369, 390, 450};
    const long long index = static_cast<long long>(master) + fragment_adjustment + 10;
    return rates[index < 0 ? 0 : index > 20 ? 20 : static_cast<int>(index)];
}

inline int Target(int master, bool enabled, Mode mode, int multiplier = DefaultMultiplier)
{
    if (!enabled || multiplier == 1) return 0;
    if (mode == Mode::Smooth) {
        const int rate = SmoothRate(master, 0, multiplier);
        return rate > SmoothThreshold ? rate : 0;
    }
    int desired = 0;
    if (mode == Mode::Nvda) {
        desired = Rate(master) * multiplier;
    } else if (master > 0) {
        const int positive = master > 10 ? 10 : master;
        const float factor = 1.0f + (positive * (multiplier - 1) / 10.0f);
        desired = static_cast<int>(Rate(master) * factor + 0.5f);
    }
    return desired > 450 ? desired : 0;
}

inline int NativeRate(int master, int fragment_adjustment, bool enabled, Mode mode,
                      int multiplier = DefaultMultiplier)
{
    const int base = Rate(master, fragment_adjustment);
    if (!enabled || multiplier == 1) return base;
    if (enabled && mode == Mode::Smooth) {
        const int rate = SmoothRate(master, fragment_adjustment, multiplier);
        return rate > SmoothThreshold ? SmoothThreshold : rate;
    }
    if (mode != Mode::Nvda) return base;
    const int multiplied = base * multiplier;
    return multiplied > 450 ? 450 : multiplied;
}

inline int PlaybackRate(int master, int fragment_adjustment, bool enabled, Mode mode,
                        int multiplier = DefaultMultiplier)
{
    if (enabled && mode == Mode::Smooth && multiplier > 1)
        return SmoothRate(master, fragment_adjustment, multiplier);
    const int target = Target(master, enabled, mode, multiplier);
    return target > 0 ? target : NativeRate(master, fragment_adjustment, enabled, mode, multiplier);
}

inline float LiveRatio(int initial_master, int current_master, int fragment_adjustment,
                      bool enabled, Mode mode, bool prepared, float preparation_factor, int prepared_rate,
                      int multiplier = DefaultMultiplier)
{
    const int baseline = prepared ? prepared_rate
        : NativeRate(initial_master, fragment_adjustment, enabled, mode, multiplier);
    const float target = static_cast<float>(PlaybackRate(current_master, fragment_adjustment, enabled, mode, multiplier));
    return target * (prepared ? preparation_factor : 1.0f) / static_cast<float>(baseline);
}
} // namespace SonicSpeed
