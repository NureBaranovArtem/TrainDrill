#pragma once

#include <cstdint>

enum class LedPattern {
    Off,
    Evacuation,
    Shelter,
    CommunicationCheck,
    Confirmed,
    NoConnection
};

constexpr uint32_t CONFIRMED_SIGNAL_MS = 3000;

/// Whether the LED is lit at the given time after the pattern started.
bool isLit(LedPattern pattern, uint32_t elapsedMs);
