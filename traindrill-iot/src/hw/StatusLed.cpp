#include "hw/StatusLed.h"

#include <Arduino.h>

namespace {
constexpr uint32_t UPDATE_INTERVAL_MS = 25;
}

StatusLed::StatusLed(uint8_t pin) : pin_(pin) {
}

void StatusLed::begin() {
    pinMode(pin_, OUTPUT);
    ticker_.attach_ms(UPDATE_INTERVAL_MS, update, this);
}

void StatusLed::show(LedPattern pattern) {
    if (pattern == pattern_) {
        return;
    }

    startedAt_ = millis();
    pattern_ = pattern;
}

void StatusLed::update(StatusLed* led) {
    digitalWrite(led->pin_, isLit(led->pattern_, millis() - led->startedAt_) ? HIGH : LOW);
}
