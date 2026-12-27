#include "core/NotifierState.h"

bool NotifierState::apply(const DeviceCommand& command, uint32_t now) {
    if (command.kind != CommandKind::Alert) {
        dropAlert();
        return false;
    }

    if (command.id == alertId_) {
        return false;
    }

    alertId_ = command.id;
    drillType_ = command.drillType;
    shownAt_ = now;
    delivered_ = false;
    pressed_ = false;
    return true;
}

bool NotifierState::press(uint32_t pressedAt) {
    const bool pressedBeforeAlert = static_cast<int32_t>(pressedAt - shownAt_) < 0;
    if (!hasAlert() || pressed_ || pressedBeforeAlert) {
        return false;
    }

    pressed_ = true;
    pressedAt_ = pressedAt;
    return true;
}

Report NotifierState::nextReport() const {
    if (!hasAlert()) {
        return Report::None;
    }

    if (!delivered_) {
        return Report::Delivered;
    }

    return pressed_ ? Report::Confirmed : Report::None;
}

void NotifierState::reportAccepted(uint32_t now) {
    switch (nextReport()) {
        case Report::Delivered:
            delivered_ = true;
            break;
        case Report::Confirmed:
            dropAlert();
            confirmed_ = true;
            confirmedAt_ = now;
            break;
        case Report::None:
            break;
    }
}

void NotifierState::dropAlert() {
    alertId_.clear();
}

void NotifierState::setOnline(bool online) {
    online_ = online;
}

LedPattern NotifierState::ledPattern(uint32_t now) const {
    if (hasAlert()) {
        switch (drillType_) {
            case DrillType::Evacuation:
                return LedPattern::Evacuation;
            case DrillType::Shelter:
                return LedPattern::Shelter;
            case DrillType::CommunicationCheck:
                return LedPattern::CommunicationCheck;
        }
    }

    if (confirmed_ && now - confirmedAt_ < CONFIRMED_SIGNAL_MS) {
        return LedPattern::Confirmed;
    }

    return online_ ? LedPattern::Off : LedPattern::NoConnection;
}

bool NotifierState::hasAlert() const {
    return !alertId_.empty();
}

const std::string& NotifierState::alertId() const {
    return alertId_;
}

uint32_t NotifierState::shownAt() const {
    return shownAt_;
}

uint32_t NotifierState::pressedAt() const {
    return pressedAt_;
}
