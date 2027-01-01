#include "config/SerialConsole.h"

namespace {
constexpr size_t MAX_LINE_LENGTH = 256;
constexpr uint16_t MIN_POLL_SECONDS = 1;
// Heartbeats are sent after a poll. Three times this interval must stay below the server's 90 s online timeout.
constexpr uint16_t MAX_POLL_SECONDS = 20;

constexpr char HELP[] =
    "Commands:\r\n"
    "  show                    print the settings\r\n"
    "  wifi <ssid> [password]  set the Wi-Fi network\r\n"
    "  server <https url>      set the server address\r\n"
    "  key <device key>        set the device key\r\n"
    "  poll <seconds>          set the poll interval, 1-20\r\n"
    "  powersave on|off        poll three times less often\r\n"
    "  reset                   restore the factory settings\r\n"
    "  reboot                  restart the notifier\r\n";

String firstWord(const String& text) {
    const int space = text.indexOf(' ');
    return space < 0 ? text : text.substring(0, space);
}

String afterFirstWord(const String& text) {
    const int space = text.indexOf(' ');
    String rest = space < 0 ? String() : text.substring(space + 1);
    rest.trim();
    return rest;
}

const char* describeSecret(const String& secret) {
    return secret.isEmpty() ? "(not set)" : "(set, hidden)";
}
}

SerialConsole::SerialConsole(Settings& settings) : settings_(settings) {
}

ConsoleEvent SerialConsole::poll() {
    while (Serial.available() > 0) {
        const char symbol = static_cast<char>(Serial.read());
        if (symbol == '\r' || symbol == '\n') {
            String line = line_;
            line_.clear();
            line.trim();
            if (!line.isEmpty()) {
                return execute(line);
            }
        } else if (symbol == '\b' || symbol == 0x7F) {
            line_.remove(line_.length() - 1);
        } else if (line_.length() < MAX_LINE_LENGTH) {
            line_ += symbol;
        }
    }

    return ConsoleEvent::None;
}

ConsoleEvent SerialConsole::execute(const String& line) {
    const String command = firstWord(line);
    const String arguments = afterFirstWord(line);

    if (command == "show") {
        printSettings();
        return ConsoleEvent::None;
    }

    if (command == "wifi") {
        return setWifi(arguments);
    }

    if (command == "server") {
        return setServer(arguments);
    }

    if (command == "key") {
        return setDeviceKey(arguments);
    }

    if (command == "poll") {
        return setPollInterval(arguments);
    }

    if (command == "powersave") {
        return setPowerSave(arguments);
    }

    if (command == "reset") {
        return resetToDefaults();
    }

    if (command == "reboot") {
        return ConsoleEvent::RebootRequested;
    }

    Serial.print(HELP);
    return ConsoleEvent::None;
}

ConsoleEvent SerialConsole::setWifi(const String& arguments) {
    if (arguments.isEmpty()) {
        Serial.println("Usage: wifi <ssid> [password]");
        return ConsoleEvent::None;
    }

    settings_.wifiSsid = firstWord(arguments);
    settings_.wifiPassword = afterFirstWord(arguments);
    return save(ConsoleEvent::WifiChanged);
}

ConsoleEvent SerialConsole::setServer(String url) {
    while (url.endsWith("/")) {
        url.remove(url.length() - 1);
    }

    if (!url.startsWith("https://")) {
        Serial.println("The server address must start with https://");
        return ConsoleEvent::None;
    }

    settings_.serverUrl = url;
    return save(ConsoleEvent::SettingsChanged);
}

ConsoleEvent SerialConsole::setDeviceKey(const String& key) {
    if (key.isEmpty()) {
        Serial.println("Usage: key <device key>");
        return ConsoleEvent::None;
    }

    settings_.deviceKey = key;
    return save(ConsoleEvent::SettingsChanged);
}

ConsoleEvent SerialConsole::setPollInterval(const String& seconds) {
    const long value = seconds.toInt();
    if (value < MIN_POLL_SECONDS || value > MAX_POLL_SECONDS) {
        Serial.printf("The poll interval must be %u-%u seconds\r\n", MIN_POLL_SECONDS, MAX_POLL_SECONDS);
        return ConsoleEvent::None;
    }

    settings_.pollSeconds = static_cast<uint16_t>(value);
    return save(ConsoleEvent::SettingsChanged);
}

ConsoleEvent SerialConsole::setPowerSave(const String& mode) {
    if (mode != "on" && mode != "off") {
        Serial.println("Usage: powersave on|off");
        return ConsoleEvent::None;
    }

    settings_.powerSave = mode == "on";
    return save(ConsoleEvent::SettingsChanged);
}

ConsoleEvent SerialConsole::resetToDefaults() {
    settings_ = Settings();
    return save(ConsoleEvent::WifiChanged);
}

ConsoleEvent SerialConsole::save(ConsoleEvent event) {
    saveSettings(settings_);
    Serial.println("Saved.");
    printSettings();
    return event;
}

void SerialConsole::printSettings() const {
    Serial.printf("Wi-Fi network:  %s\r\n", settings_.wifiSsid.c_str());
    Serial.printf("Wi-Fi password: %s\r\n", describeSecret(settings_.wifiPassword));
    Serial.printf("Server:         %s\r\n", settings_.serverUrl.isEmpty() ? "(not set)" : settings_.serverUrl.c_str());
    Serial.printf("Device key:     %s\r\n", describeSecret(settings_.deviceKey));
    Serial.printf("Poll interval:  %u s\r\n", settings_.pollSeconds);
    Serial.printf(
        "Power-save:     %s (polls every %lu s)\r\n",
        settings_.powerSave ? "on" : "off",
        static_cast<unsigned long>(settings_.pollIntervalMs() / 1000));
}
