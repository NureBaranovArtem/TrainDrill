#pragma once

#include <Arduino.h>

class WifiConnection {
public:
    void connect(const String& ssid, const String& password);

    /// Call in every loop: reconnects when the network is lost.
    void maintain();

    bool isConnected() const;

private:
    void startAttempt();

    String ssid_;
    String password_;
    uint32_t lastAttemptAt_ = 0;
    bool wasConnected_ = false;
};
