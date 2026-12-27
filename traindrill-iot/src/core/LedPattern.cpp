#include "core/LedPattern.h"

bool isLit(LedPattern pattern, uint32_t elapsedMs) {
    switch (pattern) {
        case LedPattern::Evacuation:
            return elapsedMs % 250 < 125;
        case LedPattern::Shelter: {
            const uint32_t phase = elapsedMs % 1000;
            return phase < 100 || (phase >= 200 && phase < 300);
        }
        case LedPattern::CommunicationCheck:
            return elapsedMs % 1000 < 500;
        case LedPattern::Confirmed:
            return elapsedMs < CONFIRMED_SIGNAL_MS;
        case LedPattern::NoConnection:
            return elapsedMs % 3000 < 100;
        case LedPattern::Off:
            break;
    }

    return false;
}
