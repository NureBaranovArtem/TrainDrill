#pragma once

#include <cstdint>
#include <string>

#include "core/LedPattern.h"

enum class DrillType {
    Evacuation,
    Shelter,
    CommunicationCheck
};

enum class CommandKind {
    Idle,
    Alert,
    Reboot
};

/// What the server wants the notifier to do now. The id and drill type are set only for an alert.
struct DeviceCommand {
    CommandKind kind = CommandKind::Idle;
    std::string id;
    DrillType drillType = DrillType::Evacuation;
};

enum class Report {
    None,
    Delivered,
    Confirmed
};

/// The alert the notifier is handling and what it still has to report about it.
/// All times are in milliseconds since the device started and may wrap around.
class NotifierState {
public:
    /// Returns true if the command starts a new alert.
    bool apply(const DeviceCommand& command, uint32_t now);

    /// Returns false if there is no alert to confirm or it is already confirmed.
    bool press(uint32_t pressedAt);

    /// The next report to send. A delivery always comes before its confirmation.
    Report nextReport() const;

    void reportAccepted(uint32_t now);
    void dropAlert();
    void setOnline(bool online);

    LedPattern ledPattern(uint32_t now) const;

    bool hasAlert() const;
    const std::string& alertId() const;
    uint32_t shownAt() const;
    uint32_t pressedAt() const;

private:
    std::string alertId_;
    DrillType drillType_ = DrillType::Evacuation;
    uint32_t shownAt_ = 0;
    uint32_t pressedAt_ = 0;
    uint32_t confirmedAt_ = 0;
    bool delivered_ = false;
    bool pressed_ = false;
    bool confirmed_ = false;
    bool online_ = false;
};
