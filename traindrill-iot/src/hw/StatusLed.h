#pragma once

#include <Ticker.h>

#include <atomic>

#include "core/LedPattern.h"

/// Plays LED patterns from a timer, so they keep running while a request blocks the main loop.
class StatusLed {
public:
    explicit StatusLed(uint8_t pin);

    void begin();
    void show(LedPattern pattern);

private:
    static void update(StatusLed* led);

    const uint8_t pin_;
    Ticker ticker_;
    std::atomic<LedPattern> pattern_{LedPattern::Off};
    std::atomic<uint32_t> startedAt_{0};
};
