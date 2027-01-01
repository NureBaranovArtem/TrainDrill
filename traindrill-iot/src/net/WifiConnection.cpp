#include "net/WifiConnection.h"

#include <WiFi.h>

namespace {
constexpr uint32_t RETRY_INTERVAL_MS = 15000;
}

void WifiConnection::connect(const String& ssid, const String& password) {
    ssid_ = ssid;
    password_ = password;
    WiFi.mode(WIFI_STA);
    WiFi.setAutoReconnect(false);
    startAttempt();
}

void WifiConnection::maintain() {
    const bool connected = isConnected();
    if (connected != wasConnected_) {
        wasConnected_ = connected;
        if (connected) {
            Serial.printf("[wifi] Connected, address %s\r\n", WiFi.localIP().toString().c_str());
        } else {
            Serial.println("[wifi] Connection lost");
        }
    }

    if (!connected && millis() - lastAttemptAt_ >= RETRY_INTERVAL_MS) {
        startAttempt();
    }
}

bool WifiConnection::isConnected() const {
    return WiFi.status() == WL_CONNECTED;
}

void WifiConnection::startAttempt() {
    Serial.printf("[wifi] Connecting to %s\r\n", ssid_.c_str());
    lastAttemptAt_ = millis();
    WiFi.disconnect();
    WiFi.begin(ssid_.c_str(), password_.c_str());
}
