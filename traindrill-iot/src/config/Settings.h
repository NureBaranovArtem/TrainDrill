#pragma once

#include <Arduino.h>

/// The initial values are the factory defaults.
struct Settings {
    String wifiSsid = "Wokwi-GUEST";
    String wifiPassword;
    String serverUrl;
    String deviceKey;
    uint16_t pollSeconds = 3;
    bool powerSave = false;

    uint32_t pollIntervalMs() const;
};

Settings loadSettings();
void saveSettings(const Settings& settings);
