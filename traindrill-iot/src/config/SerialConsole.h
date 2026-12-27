#pragma once

#include "config/Settings.h"

enum class ConsoleEvent {
    None,
    SettingsChanged,
    WifiChanged,
    RebootRequested
};

class SerialConsole {
public:
    explicit SerialConsole(Settings& settings);

    /// Handles at most one command and never waits for input.
    ConsoleEvent poll();

private:
    ConsoleEvent execute(const String& line);
    ConsoleEvent setWifi(const String& arguments);
    ConsoleEvent setServer(String url);
    ConsoleEvent setDeviceKey(const String& key);
    ConsoleEvent setPollInterval(const String& seconds);
    ConsoleEvent setPowerSave(const String& mode);
    ConsoleEvent resetToDefaults();
    ConsoleEvent save(ConsoleEvent event);
    void printSettings() const;

    Settings& settings_;
    String line_;
};
